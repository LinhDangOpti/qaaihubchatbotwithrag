using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.StructuredData;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.WebApi.Models.Kaltura;
using Newtonsoft.Json;
using Qbank.Connector.EpiCore.Interfaces;
using System;
using System.IO;
using System.Linq;
using Qbank.Connector.EpiCore.Extend.Models;
using SixLabors.ImageSharp;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Helper methods for MediaData, ImageFile content types
    /// </summary>
    public static class MediaHelpers
    {
        private static readonly IBlobFactory BlobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
        private static readonly IContentRepository ContentRepo = ServiceLocator.Current.GetInstance<IContentRepository>();

        /// <summary>
        /// Saves the image file from a stream to the specified container with file name and extension.
        /// </summary>
        /// <param name="fileStream">The file stream.</param>
        /// <param name="extension">The extension.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="description">Description of the file</param>
        /// <param name="container">The container.</param>
        /// <remarks>The fileStream from the WebClient.OpenRead(string) is a ConnectStream seems can't work, instead use a MemoryStream filled with data from WebClient.DownloadData(string)</remarks>
        public static ImageFile SaveImageFile(Stream fileStream, string extension, string fileName, string description, ContentReference container)
        {
            var media = ContentRepo.GetDefault<ImageFile>(container);
            media.Name = $"{fileName}{extension}";
            media.Title = fileName;
            media.Description = description;

            // Create a blob in the binary container
            var blob = BlobFactory.CreateBlob(media.BinaryDataContainer, extension);
            blob.Write(fileStream);

            // Assign blob to media
            media.BinaryData = blob;

            // Publish changes
            ContentRepo.Save(media, SaveAction.Publish, AccessLevel.NoAccess);

            return media;
        }

        /// <summary>
        /// Saves the office file from a stream to the specified container with file name and extension.
        /// </summary>
        /// <param name="fileStream">The file stream.</param>
        /// <param name="extension">The extension.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="description">Description of the file</param>
        /// <param name="container">The container.</param>
        /// <remarks>The fileStream from the WebClient.OpenRead(string) is a ConnectStream seems can't work, instead use a MemoryStream filled with data from WebClient.DownloadData(string)</remarks>
        public static OfficeFile SaveOfficeFile(Stream fileStream, string extension, string fileName, string description, ContentReference container)
        {
            var media = ContentRepo.GetDefault<OfficeFile>(container);
            media.Name = $"{fileName}{extension}";
            media.Description = description;

            // Create a blob in the binary container
            var blob = BlobFactory.CreateBlob(media.BinaryDataContainer, extension);
            blob.Write(fileStream);

            // Assign blob to media
            media.BinaryData = blob;

            // Publish changes
            ContentRepo.Save(media, SaveAction.Publish, AccessLevel.NoAccess);

            return media;
        }

        /// <summary>
        /// Gets the image dimension base on content from EPi Blob.
        /// </summary>
        /// <param name="blob">The EPi blob.</param>
        /// <remarks>This cannot be called in the above SaveImageFile method, the error is "Parameter is not valid"</remarks>
        public static Tuple<int, int> GetImageDimension(Blob blob)
        {
            // Attempt to read image's dimension from file header
            try
            {
                using (var fileStream = blob.OpenRead())
                {
                    var size = ImageDecoderExtensions.GetDimensions(fileStream);
                    return new Tuple<int, int>(size.Width, size.Height);
                }
            }
            catch (ArgumentException)
            {
                // Could not read image dimension from file header, loading the whole file to memory to determine dimension.
                // Update image file dimension. Memory stream is used to avoid exception when reading large image over network
                // Reset file stream position before copying
                using (var fileStream = blob.OpenRead())
                {
                    var memoryStream = new MemoryStream();
                    fileStream.CopyTo(memoryStream);
                    memoryStream.Position = 0;

                    using (var img = System.Drawing.Image.FromStream(memoryStream, false, false))
                    {
                        return new Tuple<int, int>(img.Width, img.Height);
                    }
                }
            }
        }

        /// <summary>
        /// Reads the stream from azure blob storage. This method was created to work around the bug in default EPiServer.Azure package with large blob size.
        /// Note: This method is slow and inefficient because it need to read the entire blob and copy it to local memory stream before the data could be used.
        /// Use with caution.
        /// </summary>
        /// <param name="media">The media data object with its Blob.</param>
        public static MemoryStream ReadToMemoryStream(this MediaData media)
        {
            var memoryStream = new MemoryStream();
            using (var stream = media.BinaryData.OpenRead())
            {
                // Need to copy to local memory stream as default EPiServer.Azure package has a bug
                // and it won't work with large file size (exception: System.ArgumentException: 'Parameter is not valid.')
                stream.CopyTo(memoryStream);
            }

            // Rewind the memory stream position to 0
            memoryStream.Position = 0;

            return memoryStream;
        }

        /// <summary>
        /// Converts the azure blob to bytes. This method calls the ReadToMemoryStream method so it does not have good performance. Use with caution.
        /// </summary>
        /// <param name="media">The media data object.</param>
        public static byte[] ConvertToBytes(this MediaData media)
        {
            var memoryStream = media.ReadToMemoryStream();
            return memoryStream.ToArray();
        }

        /// <summary>
        /// Gets the Kaltura video ID from QBank media (through QBank metadata).
        /// </summary>
        /// <param name="media">The QBank media.</param>
        /// <returns></returns>
        public static string GetQBankKalturaId(this IQBankEpiMedia media)
        {
            return media?.GetPropertyDataCollection().FirstOrDefault(p => string.Equals(p.SystemName, "kalturaid"))?.Value;
        }

        public static string GetQBankAltText(this IQBankEpiMedia media)
        {
            return media?.GetPropertyDataCollection().FirstOrDefault(p => string.Equals(p.SystemName, "alt_text"))?.Value ?? string.Empty;
        }

        public static string GetQBankAltText(this ContentReference image)
        {
            if (!ContentReference.IsNullOrEmpty(image) && ContentRepo.TryGet<QBankMedia>(image, out var qbankMedia) && qbankMedia != null)
            {
                return qbankMedia.GetPropertyDataCollection().FirstOrDefault(p => string.Equals(p.SystemName, "alt_text"))?.Value ?? string.Empty;
            }

            return null;
        }
        
        public static string GetMediaName(this ContentReference image)
        {
            if (ContentReference.IsNullOrEmpty(image))
            {
                return string.Empty;
            }

            return ContentRepo.TryGet<ImageData>(image, out var content)
                ? Path.GetFileNameWithoutExtension(content.Name)
                : string.Empty;
        }

        /// <summary>
        /// Verify if a qbank media blob is animated or not
        /// </summary>
        /// <param name="qbankMedia"></param>
        /// <returns></returns>
        public static bool IsAnimatedImage(this MyQbankMedia qbankMedia)
        {
            try
            {
                if (qbankMedia.BinaryData == null) return false;
                using var stream = qbankMedia.BinaryData.OpenRead();
                using var image = Image.Load(stream);
                return image.Frames.Count > 1;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        public static SchemaVideo CreateVideoSchema(
            VideoDataModel videoData,
            string kalturaMediaInformation,
            IHasYoutubeMicroData youtubeMicroDataBlock,
            string youtubeUrl,
            string thumbnailUrl = "")
        {
            if (videoData == null) return null;
            videoData.KalturaMediaData = !string.IsNullOrEmpty(kalturaMediaInformation)
                ? JsonConvert.DeserializeObject<KalturaMediaEntry>(kalturaMediaInformation)
                : null;
            videoData.YoutubeMicrodata = ViewModelHelpers.GetYoutubeMicrodata(youtubeMicroDataBlock);
            videoData.EntryId = youtubeUrl;
            return CreateVideoSchema(videoData, thumbnailUrl);
        }
        
        public static SchemaVideo CreateVideoSchema(VideoDataModel videoData, string thumbnailUrl = "")
        {
            if (videoData == null) return null;
            return videoData.KalturaMediaData?.ToVideoSchema(videoData, thumbnailUrl)
                   ?? videoData.YoutubeMicrodata?.ToVideoSchema(videoData.YoutubeUrl);
        }
    }
}