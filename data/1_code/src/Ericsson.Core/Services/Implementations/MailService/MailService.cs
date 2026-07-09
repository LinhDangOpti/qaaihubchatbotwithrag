using EPiServer.Notification;
using EPiServer.Notification.Internal;
using Ericsson.Core.Models;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.MailService;
using MimeKit;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Implementations.MailService
{
    public class MailService : IMailService
    {
        private readonly ISmtpClient _smtpClient;
        private readonly NotificationOptions _sender;
        private readonly IWebsiteLogger _logger;

        public MailService(ISmtpClient smtpClient, NotificationOptions sender, IWebsiteLogger logger)
        {
            _smtpClient = smtpClient;
            _sender = sender;
            _logger = logger;
        }

        public async Task<bool> SendAsync(MailRequest mailRequest)
        {
            try
            {
                var senderName = !string.IsNullOrEmpty(mailRequest.SenderName)
                    ? mailRequest.SenderName
                    : _sender.NotificationEmailDisplayName;
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(senderName, _sender.NotificationEmailAddress));
                
                if (!string.IsNullOrWhiteSpace(mailRequest.ToEmail))
                {
                    email.To.Add(MailboxAddress.Parse(mailRequest.ToEmail));
                }
               
                if (mailRequest.CcTo?.Any() == true)
                {
                    foreach (var ccMail in mailRequest.CcTo)
                    {
                        if (MailboxAddress.TryParse(ccMail, out var ccMailAddress))
                        {
                            email.Cc.Add(ccMailAddress);
                        }
                    }
                }
                email.Subject = mailRequest.Subject;

                var builder = new BodyBuilder();
                if (mailRequest.Attachments != null)
                {
                    byte[] fileBytes;
                    foreach (var file in mailRequest.Attachments)
                    {
                        if (file.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                file.CopyTo(ms);
                                fileBytes = ms.ToArray();
                            }
                            builder.Attachments.Add(file.FileName, fileBytes, ContentType.Parse(file.ContentType));
                        }
                    }
                }

                builder.HtmlBody = mailRequest.Body;
                email.Body = builder.ToMessageBody();
                await _smtpClient.SendAsync(email);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to send email");
                return false;
            }

            return true;
        }
    }
}