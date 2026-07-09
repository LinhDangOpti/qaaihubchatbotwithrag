#nullable enable
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Services.ContentLogger;

[ServiceConfiguration(typeof(IContentLogService), Lifecycle = ServiceInstanceScope.Singleton)]
public class ContentLogService : IContentLogService
{
    private readonly IContentRepository _contentRepository;
    private const string RootFolderName = "ContentLog";
    private readonly IBlobFactory _blobFactory;
    private readonly IWebsiteLogger _websiteLogger;

    public ContentLogService(IContentRepository contentRepository, IBlobFactory blobFactory,
        IWebsiteLogger websiteLogger)
    {
        _contentRepository = contentRepository;
        _blobFactory = blobFactory;
        _websiteLogger = websiteLogger;
    }

    public virtual async Task<ContentReference?> WriteContentLog(ContentReference parent, string logName,
        StringBuilder messageBuilder, string extension = ".txt")
    {
        try
        {
            var mediaFile = parent.GetOrCreateChildNode<GenericMedia>(logName).CreateWritableClone() as GenericMedia;
            var blob = _blobFactory.CreateBlob(mediaFile!.BinaryDataContainer, ".txt");
            await using (var stream = blob.OpenWrite())
            {
                await using (var streamWriter = new StreamWriter(stream))
                {
                    await streamWriter.WriteLineAsync(messageBuilder);
                }
            }

            mediaFile.BinaryData = blob;
            var savedId = _contentRepository.Save(mediaFile, SaveAction.Publish, AccessLevel.NoAccess);

            return savedId;
        }
        catch (Exception e)
        {
            _websiteLogger.Error(e, "An error occured while logging to the content log");
            return null;
        }
    }
}

public interface IContentLogService
{
    Task<ContentReference?> WriteContentLog(ContentReference parent, string logName, StringBuilder messageBuilder,
        string extension = ".txt");
}