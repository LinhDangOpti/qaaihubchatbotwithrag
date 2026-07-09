using EPiServer;
using EPiServer.Core;
using EPiServer.Find.Helpers.Text;
using EPiServer.Forms.Core;
using EPiServer.Forms.Core.Data.Internal;
using EPiServer.Forms.Core.Internal;
using EPiServer.Forms.Core.Models;
using EPiServer.Forms.EditView;
using EPiServer.Forms.EditView.SpecializedProperties;
using EPiServer.Forms.Helpers.Internal;
using EPiServer.Forms.Implementation.Actors;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Logging;
using EPiServer.Notification;
using EPiServer.Notification.Internal;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Microsoft.AspNetCore.StaticFiles;
using MimeKit;
using MimeKit.Cryptography;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Ericsson.Core.Business.EPiForms
{
    /*This is a custom actor to send emails with uploaded files as attachments rather than links
    Most code here (except SendEmailWithAttachments) is copied from episerver forms original SendEmailAfterSubmissionActor.*/
    public class SendEmailWithAttachmentsAfterSubmissionActor : SendEmailAfterSubmissionActor, IUIPropertyCustomCollection
    {
        private readonly Injected<CustomPlaceHolderService> _placeHolderService;
        private ISmtpClient _smtpClient;
        private static readonly object Lock = new object();
        private readonly bool _sendMessageInHtmlFormat;
        private readonly IContentRepository _contentRepository;
        private readonly ContentAssetHelper _contentAssetHelper;
        private readonly FormBusinessService _formBusinessService;
        public override bool IsSyncedWithSubmissionProcess => true; // Synchronize this actor with the submission to prevent the issue of the HttpContext being disposed while the stream is being read

        public SendEmailWithAttachmentsAfterSubmissionActor(IContentRepository contentRepository,
            ContentAssetHelper contentAssetHelper, FormBusinessService formBusinessService)
        {
            _sendMessageInHtmlFormat = _formConfig.Service.SendMessageInHTMLFormat;
            SetupSmtpClient();
            _contentRepository = contentRepository;
            _contentAssetHelper = contentAssetHelper;
            _formBusinessService = formBusinessService;
        }

        public override object Run(object input)
        {
            var model = Model as IEnumerable<EmailTemplateActorModel>;
            if (model == null || !model.Any())
            {
                DeleteUploadedFiles(FormIdentity, SubmissionData.Id);
                return null;
            }

            foreach (var emailConfig in model)
            {
                SendMessage(emailConfig);
            }

            // Delete the files after email has been sent.
            DeleteUploadedFiles(FormIdentity, SubmissionData.Id);
            return null;
        }

        public override Type PropertyType => typeof(PropertyEmailTemplateActorList);

        private void SendMessage(EmailTemplateActorModel emailConfig)
        {
            var toEmails = emailConfig.ToEmails;
            if (string.IsNullOrEmpty(toEmails))
            {
                _logger.Debug("There is no ToEmails to send. Skip.");
            }
            else
            {
                var bodyPlaceHolders = RemoveHyperlinkInAttachments(this.GetBodyPlaceHolders(null));
                _logger.Debug("Raw To field = {0}.", (object)toEmails);
                var source = _placeHolderService.Service.Replace(toEmails, bodyPlaceHolders, false).SplitBySeparators(new string[]
                {
                    ",",
                    ";",
                    Environment.NewLine
                }).Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e.Trim()).Distinct();
                if (source != null)
                {
                    if (source.Count() != 0)
                    {
                        try
                        {
                            _logger.Debug("Preparing message subject, body");
                            var subjectPlaceHolders = GetSubjectPlaceHolders(null);
                            var placeHolderService = _placeHolderService;
                            var str = HttpUtility.HtmlDecode(new Regex("(\r\n|\r|\n)").Replace(placeHolderService.Service.Replace(emailConfig.Subject, subjectPlaceHolders, false), " "));
                            var template = HttpUtility.HtmlDecode(emailConfig.Body == null ? string.Empty : _formBusinessService.ToHtmlStringWithFriendlyUrls(emailConfig.Body));
                            placeHolderService = _placeHolderService;
                            var content = placeHolderService.Service.Replace(template, bodyPlaceHolders, false);
                            var message = new MimeMessage { Subject = str };
                            var subtype = _sendMessageInHtmlFormat ? "html" : "plain";
                            content = ReplaceMultipleSpacesWithNbsp(content);
                            message.Body = new TextPart(subtype, RewriteUrls(content) as object);
                            if (!string.IsNullOrEmpty(emailConfig.FromEmail))
                            {
                                _logger.Debug("Raw From field = {0}.", (object)emailConfig.FromEmail);
                                placeHolderService = this._placeHolderService;
                                var text = placeHolderService.Service.Replace(emailConfig.FromEmail, subjectPlaceHolders, false);
                                _logger.Debug("Set message.From = {0}.", (object)text);
                                message.From.Add(InternetAddress.Parse(text));
                            }
                            if (!message.From.Any())
                            {
                                var instance = ServiceProviderExtensions.GetInstance<NotificationOptions>(ServiceLocator.Current);
                                if (!string.IsNullOrEmpty(instance?.NotificationEmailAddress))
                                {
                                    _logger.Debug("Set message.From = " + instance.NotificationEmailAddress);
                                    message.From.Add(new MailboxAddress(instance.NotificationEmailDisplayName, instance.NotificationEmailAddress));
                                }
                            }
                            foreach (var text in source)
                            {
                                try
                                {
                                    _logger.Debug("Try to set message.To = {0}.", (object)text);
                                    message.To.Add(InternetAddress.Parse(text));
                                }
                                catch (Exception ex)
                                {
                                    _logger.Debug(string.Format("{0} is not valid email addresses for email.To (invalid email from Visitor, or no email because malconfiguration of Editor). \n\\We cannot do anything in this case, we will simply ignore sending to this email address", text), ex);
                                }
                            }
                            _logger.Debug("Sending message: '{0}'.", !string.IsNullOrEmpty(message.Subject) ? message.Subject : string.Empty);
                            lock (Lock)
                            {
                                SendEmailWithAttachments(message);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error("Failed to send email", ex);
                            return;
                        }
                    }
                }
                _logger.Debug("There is no ToEmails to send. Skip.");
            }
        }

        public bool SendEmailWithAttachments(MimeMessage message)
        {
            try
            {
                // Create the multipart to hold the body and attachment
                var multipart = new Multipart("mixed")
                {
                    message.Body
                };

                foreach (var postedFile in HttpRequestContext.Form.Files)
                {
                    if (postedFile == null) continue;
                    
                    using var stream = postedFile.OpenReadStream();
                    stream.Position = 0;
                    stream.Seek(0, SeekOrigin.Begin);

                    var fileLength = stream.Length;
                    var byteContent = new byte[fileLength];
                    stream.Read(byteContent, 0, (int)fileLength);
                    var memStream = new MemoryStream(byteContent);
                    var fileName = Path.GetFileName(postedFile.FileName);
                    var extension = Path.GetExtension(postedFile.FileName).Replace(".", string.Empty);
                    new FileExtensionContentTypeProvider().TryGetContentType(fileName, out var contentType);

                    // create an image attachment for the file located at path
                    var attachment = new MimePart(contentType ??  "application/octet-stream", extension)
                    {
                        Content = new MimeContent(memStream),
                        ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                        ContentTransferEncoding = ContentEncoding.Base64,
                        FileName = fileName
                    };

                    multipart.Add(attachment);
                }

                message.Body = multipart;
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to get uploaded files: {0}", ex);
            }

            var isEncryptionForm = false;
            var isMessagedEncrypted = false;
            try
            {
                //End-to-End email encryption with PGP
                var formContainerBlock = _contentRepository.Get<FormContainerBlock>(FormIdentity.Guid);

                if (formContainerBlock is EncryptionFormContainerBlock encryptionFormBlock)
                {
                    isEncryptionForm = true;
                    isMessagedEncrypted = EncryptMessage(message, encryptionFormBlock);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Unable to encrypt the email content", ex);
            }
            
            Task.Run(() =>
            {
                try
                {
                    if (isEncryptionForm)
                    {
                        if (isMessagedEncrypted)
                        {
                            _smtpClient.SendAsync(message).Wait();
                        }
                    }
                    else
                    {
                        _smtpClient.SendAsync(message).Wait();
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("Failed to send email", ex);
                }
            });

            return true;
        }

        /// <summary>
        /// Encrypt email with PGP
        /// </summary>
        /// <param name="message"></param>
        /// <param name="currentBlock"></param>
        public bool EncryptMessage(MimeMessage message, EncryptionFormContainerBlock currentBlock)
        {
            if (currentBlock.PgpCertificates == null || !currentBlock.PgpCertificates.Any() ||
                !message.To.Mailboxes.All(i =>
                    currentBlock.PgpCertificates.Any(j =>
                        j.Email.Equals(i.Address, StringComparison.OrdinalIgnoreCase)))) return false;
            
            using var ctx = new MyGnuPGContext();

            var publicKeyString = currentBlock.PgpCertificates
                .FirstOrDefault(i => i.Email.Equals(message.To.Mailboxes.FirstOrDefault()?.Address))?.PublicKey;

            if (string.IsNullOrEmpty(publicKeyString))
                return false;
            
            try
            {
                var publicKey = PgpHelper.ReadPublicKeyFromText(publicKeyString);

                var ring = new PgpPublicKeyRing(publicKey.GetEncoded());
                var bundle = new PgpPublicKeyRingBundle(new[] { ring });

                if (!ctx.PublicKeyRingBundle.Contains(publicKey.KeyId))
                {
                    ctx.Import(bundle);
                }
                
                message.Body = MultipartEncrypted.Encrypt(ctx, message.To.Mailboxes, message.Body);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error("An error is occurred when encrypting message", ex);
            }
            
            return false;
        }

        protected virtual void DeleteUploadedFiles(FormIdentity formIdentity, string submissionId)
        {
            var submissionStorageFactory = ServiceLocator.Current.GetInstance<SubmissionStorageFactory>();
            var submissionStorage = submissionStorageFactory.GetStorage(formIdentity);
            var propertyBag = submissionStorage.LoadSubmissionFromStorage(formIdentity, new[]
            {
                submissionId
            }).FirstOrDefault();

            if (propertyBag == null)
                return;

            foreach (var formElementBlock in _formBusinessService.GetDisplayableFormElementBlocks(formIdentity.GetFormBlock()))
            {
                if (formElementBlock is not IFileUploadElementBlock) continue;

                var forThisBlockFolder = _contentAssetHelper.GetAssetFolder(formElementBlock.Content.ContentLink);

                if (forThisBlockFolder == null) continue;

                var uploadedFilesFolder = _contentRepository.GetChildren<ContentFolder>(forThisBlockFolder.ContentLink)
                    .FirstOrDefault(i => i.Name == "Uploaded Files");

                if (uploadedFilesFolder == null) continue;

                try
                {
                    _contentRepository.DeleteChildren(uploadedFilesFolder.ContentLink, true, AccessLevel.NoAccess);
                }
                catch (Exception ex)
                {
                    _logger.Error("Failed to delete files: ", ex);
                }
            }
        }

        #region Helpers

        private IEnumerable<PlaceHolder> RemoveHyperlinkInAttachments(IEnumerable<PlaceHolder> bodyPlaceHolders)
        {
            foreach (var placeHolder in bodyPlaceHolders)
            {
                if (placeHolder.Value.Contains("/assets/content/"))
                {
                    var pattern = @"<a\s+href=""[^""]*/assets/content/[^""]*""[^>]*>(.*?)<\/a>";
                    
                    //By default, HTML always display only one space. So we need to replace double spaces or more by &nbsp;
                    //to make sure it shows exactly user submitted.
                    placeHolder.Value = Regex.Replace(ReplaceMultipleSpacesWithNbsp(placeHolder.Value), pattern, "$1", RegexOptions.IgnoreCase);
                }
            }

            return bodyPlaceHolders;
        }

        private string ReplaceMultipleSpacesWithNbsp(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }
        
            // Regex pattern to match two or more consecutive spaces
            var pattern = " {2,}";
        
            // Replace matches with &nbsp;
            return Regex.Replace(input, pattern, match => new string(' ', match.Value.Length).Replace(" ", "&nbsp;"));
        }
        
        #endregion

        private void SetupSmtpClient() => _smtpClient = ServiceLocator.Current.GetInstance<ISmtpClient>();
    }
}
