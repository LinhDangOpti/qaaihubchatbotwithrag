using System;
using EPiServer;
using EPiServer.Forms.Core;
using EPiServer.Forms.Core.Data;
using EPiServer.Forms.Core.Data.Internal;
using EPiServer.Forms.Core.Models;
using EPiServer.ServiceLocation;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Forms.Implementation.Elements;
using Ericsson.Core.Models.Blocks;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Security;
using Ericsson.Core.Helpers;
using System.IO;
using EPiServer.Data.Dynamic;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Business.EPiForms;

/// <summary>
/// Encrypt submission data of "Encryption form container" only by using PGP public key
/// </summary>
[ServiceConfiguration(ServiceType = typeof(IPermanentStorage))]
public class PgpEncryptedPermanentStorage : DdsPermanentStorage
{
    private Injected<IEPiServerFormsCoreConfig> _config;
    private Injected<ProgressiveSubmitStorage> _progressiveSubmitStorage;
    private IContentRepository _contentRepository;
    private PgpPublicKey _pgpPublicKey;
    private IWebsiteLogger _logger;

    public PgpEncryptedPermanentStorage(IContentRepository contentRepository, IWebsiteLogger logger)
    {
        if (!(_config.Service is EPiServerFormsCoreConfig service))
            return;

        _contentRepository = contentRepository;
        _logger = logger;
    }

    public override Guid SaveToStorage(FormIdentity formIden, Submission submission)
    {
        Guid result;
        if (!Guid.TryParse(submission.Id, out result))
            result = _progressiveSubmitStorage.Service.SaveToStorage(formIden, submission);

        if (IsFormFinalized(submission))
        {
            string submissionId = result.ToString();

            Submission newSubmission = new Submission
            {
                Id = submissionId,
                Data = submission.Data.ToDictionary((item => item.Key), (item => item.Value))
            };


            if(IsEncryptionForm(formIden) && _pgpPublicKey != null)
                EncryptSubmission(newSubmission);
            
            result = base.SaveToStorage(formIden, newSubmission);
            
            _progressiveSubmitStorage.Service.Delete(formIden, submissionId);
        }

        return result;
    }

    public override Guid UpdateToStorage(
        Guid formSubmissionId,
        FormIdentity formIden,
        Submission submission)
    {
        if (formIden == null || submission == null)
            return formSubmissionId;

        formSubmissionId = _progressiveSubmitStorage.Service.UpdateToStorage(formSubmissionId, formIden, submission);

        if (formSubmissionId == Guid.Empty)
            return formSubmissionId;

        string str = formSubmissionId.ToString();

        if (IsFormFinalized(submission))
        {
            PropertyBag propertyBag = this._progressiveSubmitStorage.Service.LoadSubmissionFromStorage(formIden, new string[1]
            {
                str
            }).First();

            Submission newSubmission = new Submission
            {
                Id = str,
                Data = propertyBag.ToPropertyBag()
            };

            if (IsEncryptionForm(formIden) && _pgpPublicKey != null)
                EncryptSubmission(newSubmission);

            formSubmissionId = SaveToStorage(formIden, newSubmission);
        }
        return formSubmissionId;
    }

    private bool IsFormFinalized(Submission submission)
    {
        IDictionary<string, object> data = submission.Data;
        return data.ContainsKey("SYSTEMCOLUMN_FinalizedSubmission") && (bool)data["SYSTEMCOLUMN_FinalizedSubmission"];
    }

    private bool IsEncryptionForm(FormIdentity formIden)
    {
        var formBlock = _contentRepository.Get<FormContainerBlock>(formIden.Guid);

        if (formBlock is EncryptionFormContainerBlock encryptionFormContainerBlock)
        {
            if (encryptionFormContainerBlock.PgpCertificates != null &&
                encryptionFormContainerBlock.PgpCertificates.Any() &&
                !string.IsNullOrEmpty(encryptionFormContainerBlock.PgpCertificates[0].PublicKey))
            {
                try
                {
                    _pgpPublicKey = PgpHelper.ReadPublicKeyFromText(encryptionFormContainerBlock.PgpCertificates[0].PublicKey);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "Failed to read PGP public key");
                }
            }
        }

        return false;
    }

    private void EncryptSubmission(Submission submission)
    {
        if (submission?.Data == null || submission.Data.Count == 0)
            return;

        submission.Data = submission.Data.ToDictionary(item => item.Key, 
            item => item.Key.StartsWith("SYSTEMCOLUMN_") || 
                    item.Value == null ? item.Value : PgpEncrypt(item.Value.ToString()));
    }

    private string PgpEncrypt(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var inputFilePath = Path.Combine(Path.GetTempPath(), Path.ChangeExtension("pgp-input", ".txt"));
        var outputFilePath = Path.Combine(Path.GetTempPath(), Path.ChangeExtension("pgp-output", ".txt"));

        try
        {
            using (var outputFile = new StreamWriter(inputFilePath))
            {
                outputFile.WriteLine(value);
            }

            EncryptFile(outputFilePath, inputFilePath);

            string readText = File.ReadAllText(outputFilePath);

            return readText;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "An error is occurred when encrypting form submission data");

            return string.Empty;
        }
        finally
        {
            if (File.Exists(inputFilePath))
            {
                File.Delete(inputFilePath);
            }

            if (File.Exists(outputFilePath))
            {
                File.Delete(outputFilePath);
            }
        }
    }

    private void EncryptFile(string outputFileName, string inputFileName)
    {
        using (Stream output = File.Create(outputFileName))
        {
            EncryptFile(output, inputFileName, _pgpPublicKey);
        }
    }

    private void EncryptFile(Stream outputStream, string fileName, PgpPublicKey encKey)
    {
        outputStream = new ArmoredOutputStream(outputStream);

        try
        {
            byte[] bytes = CompressFile(fileName, CompressionAlgorithmTag.Zip);

            PgpEncryptedDataGenerator encGen = new PgpEncryptedDataGenerator(
                SymmetricKeyAlgorithmTag.Cast5, true, new SecureRandom());
            encGen.AddMethod(encKey);

            Stream cOut = encGen.Open(outputStream, bytes.Length);

            cOut.Write(bytes, 0, bytes.Length);
            cOut.Close();

            outputStream.Close();
        }
        catch (PgpException e)
        {
            Console.Error.WriteLine(e);

            Exception underlyingException = e.InnerException;
            if (underlyingException != null)
            {
                Console.Error.WriteLine(underlyingException.Message);
                Console.Error.WriteLine(underlyingException.StackTrace);
            }
        }
    }

    private byte[] CompressFile(string fileName, CompressionAlgorithmTag algorithm)
    {
        MemoryStream bOut = new MemoryStream();
        PgpCompressedDataGenerator comData = new PgpCompressedDataGenerator(algorithm);
        PgpUtilities.WriteFileToLiteralData(comData.Open(bOut), PgpLiteralData.Binary, new FileInfo(fileName));
        comData.Close();
        return bOut.ToArray();
    }
}