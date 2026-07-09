using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Blocks;
using Newtonsoft.Json;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using ZipFile = Ericsson.Core.Models.Media.ZipFile;

namespace Ericsson.Core.Helpers
{
    public class EmbeddableApplicationBlockHelper
    {
        /// <summary>
        /// Temporary folder location to store unzipped files
        /// </summary>
        private const string TempFolderLocation = "EmbeddableAppBlock";

        /// <summary>
        /// Root temporary asset folder name to store temporary asset folder when publishing block
        /// </summary>
        private const string RootTempAssetFolderName = "Temp Asset Folder";

        /// <summary>
        /// Current embeddable application block
        /// </summary>
        private EmbeddableApplicationBlock ApplicationBlock { get; set; }

        /// <summary>
        /// Current blob file
        /// </summary>
        private Blob Blob { get; set; }

        /// <summary>
        /// The manifest object
        /// </summary>
        private EmbeddableApplicationManifest Manifest { get; set; }

        private static readonly IContentRepository _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
        private static readonly IContentVersionRepository _contentVersionRepository = ServiceLocator.Current.GetInstance<IContentVersionRepository>();
        private static readonly IContentTypeRepository _contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
        private static readonly IBlobFactory _blobFactory = ServiceLocator.Current.GetInstance<IBlobFactory>();
        private static readonly ContentMediaResolver _contentMediaResolver = ServiceLocator.Current.GetInstance<ContentMediaResolver>();
        private static readonly ContentAssetHelper _contentAssetHelper = ServiceLocator.Current.GetInstance<ContentAssetHelper>();

        /// <summary>
        /// Short cut for handling when publishing embeddable application block
        /// </summary>
        /// <param name="block">Embeddable application block</param>
        /// <param name="contentEvent">The content event args</param>
        public static void HandlePublishingBlock(EmbeddableApplicationBlock block, ContentEventArgs contentEvent)
        {
            try
            {
                if (!ContentReference.IsNullOrEmpty(block.EmbeddablePackage))
                {
                    // Get zip file blob first
                    var zipFileBlob = _contentRepository.Get<IContent>(block.EmbeddablePackage);
                    var zipFileVersion = _contentVersionRepository.LoadPublished(block.EmbeddablePackage);

                    if (block.LastPackageWorkId != zipFileVersion.ContentLink.WorkID)
                    {
                        // Validate if this content reference is zip file or not
                        // The onPublishing event will be trigger before property validation, so have to recheck content type here
                        if (!(zipFileBlob is ZipFile))
                            return;

                        // Cast back to zip file
                        var zipFile = zipFileBlob as ZipFile;

                        // Start unzip
                        var helper = new EmbeddableApplicationBlockHelper();
                        helper.ApplicationBlock = block;
                        helper.ExtractZipFile(zipFile);

                        // Set current package work id
                        block.LastPackageWorkId = zipFileVersion.ContentLink.WorkID;
                    }
                }
            }
            catch (Exception exception)
            {
                // Cancel action and display error message
                contentEvent.CancelAction = true;
                contentEvent.CancelReason = exception.Message;
            }
        }

        /// <summary>
        /// Short cut for handling when block has been published
        /// </summary>
        /// <param name="block">Embeddable application block</param>
        public static void HandlePublishedBlock(EmbeddableApplicationBlock block)
        {
            // Only run if there is temp asset folder, this is the case when user creates block by click on the "create a new block" link inside the content area
            if (block.TempAssetFolder > 0)
            {
                var tempFolderRef = new ContentReference(block.TempAssetFolder);

                // Check temp asset folder if it exists
                // If temp asset folder does not exist, the folder was deleted and we can ignore it
                ContentAssetFolder tempFolder;
                if (!_contentRepository.TryGet(tempFolderRef, out tempFolder))
                    return;

                try
                {
                    var blockAssetFolder = _contentAssetHelper.GetOrCreateAssetFolder((block as IContent).ContentLink);
                    if (blockAssetFolder.ContentLink.ID != block.TempAssetFolder)
                    {
                        // Move all assets from temp asset folder to block asset folder
                        var assets = _contentRepository.GetChildren<IContentData>(tempFolderRef).Cast<IContent>();
                        foreach (var asset in assets)
                        {
                            _contentRepository.Move(asset.ContentLink, blockAssetFolder.ContentLink);
                        }
                    }
                }
                finally
                {
                    if (_contentRepository.TryGet(tempFolderRef, out tempFolder))
                    {
                        _contentRepository.Delete(tempFolderRef, true, AccessLevel.NoAccess);
                    }
                }
            }
        }

        /// <summary>
        /// Extract zip file to temp folder
        /// </summary>
        /// <param name="zipFileBlob"></param>
        private void ExtractZipFile(ZipFile zipFileBlob)
        {
            Blob = zipFileBlob.BinaryData;

            // Check temp folder if it exists or not
            var tempFolder = Path.Combine(Path.GetTempPath(), TempFolderLocation);
            var tempFolderInfo = new DirectoryInfo(tempFolder);
            if (!Directory.Exists(tempFolder))
                Directory.CreateDirectory(tempFolder);

            // Read blob into stream and start unzip all files
            using var zipStream = Blob.OpenRead();
            var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);
            foreach (var zipArchiveEntry in archive.Entries)
            {
                string completeFileName = zipArchiveEntry.FullName;
                int idx = completeFileName.LastIndexOf('/');

                if (completeFileName.Contains('/'))
                {
                    string folderName = completeFileName.Substring(0, idx);

                    var combine = Path.Combine(tempFolder, folderName);

                    if (!Directory.Exists(combine))
                        Directory.CreateDirectory(combine);
                }

                if (!string.IsNullOrEmpty(Path.GetExtension(completeFileName)))
                {
                    var destinationFileName = Path.Combine(tempFolder, completeFileName);

                    zipArchiveEntry.ExtractToFile(destinationFileName, true);
                }
            }

            archive.Dispose();

            PostExtractPackage(tempFolder);
        }

        /// <summary>
        /// Trigger when zip file has been extracted
        /// </summary>
        /// <param name="folder">Target folder after zip extract</param>
        private void PostExtractPackage(string folder)
        {
            var locationInfo = new DirectoryInfo(folder);

            try
            {
                // Verify package files and get information
                VerifyPackageFiles(locationInfo);

                // Start upload all files to block asset folder
                UploadToBlockAssetFolder(locationInfo);

                // Save manifest content to block
                ApplicationBlock.ApplicationConfigurations = JsonConvert.SerializeObject(Manifest, Formatting.None);
            }
            finally
            {
                // Delete temp folder
                locationInfo.Delete(true);
            }
        }

        /// <summary>
        /// Verify files in package, especially manifest.json and main html file
        /// </summary>
        /// <param name="locationInfo"></param>
        private void VerifyPackageFiles(DirectoryInfo locationInfo)
        {
            // Verify manifest.json file
            var manifestFileInfo = new FileInfo(Path.Combine(locationInfo.FullName, "manifest.json"));
            if (!manifestFileInfo.Exists)
                throw new Exception("manifest.json does not exist");

            using (var streamReader = manifestFileInfo.OpenText())
            {
                var manifestContent = streamReader.ReadToEnd();

                // Try to convert to manifest object
                Manifest = ConvertToManifestObject(manifestContent);

                // Validate manifest file, make sure it's json
                if (Manifest == null)
                    throw new Exception("manifest.json is not a valid json structure");
            }

            // Verify main html
            if (Manifest.Dependencies == null || string.IsNullOrEmpty(Manifest.Dependencies.MainHtml))
                throw new Exception("Main html cannot be empty");

            var mainHtmlInfo = new FileInfo(Path.Combine(locationInfo.FullName, Manifest.Dependencies.MainHtml.TrimStart('/')));
            if (!mainHtmlInfo.Exists)
                throw new Exception($"{Manifest.Dependencies.MainHtml} does not exist in package");

            // Save main html content into block
            using (var streamReader = mainHtmlInfo.OpenText())
            {
                var mainHtmlContent = streamReader.ReadToEnd();

                ApplicationBlock.MainHtmlContent = mainHtmlContent;
            }

            // Verify all local resources
            if (Manifest.Dependencies.Resources != null)
            {
                foreach (var resource in Manifest.Dependencies.Resources.Where(r => r.IsLocal))
                {
                    var resourceInfo = new FileInfo(Path.Combine(locationInfo.FullName, resource.Path.TrimStart('/')));
                    if (!resourceInfo.Exists)
                        throw new Exception($"{resource.Path} does not exist in package");
                }
            }
        }

        /// <summary>
        /// Upload to azure storage
        /// </summary>
        /// <param name="locationInfo"></param>
        /// <param name="basePath"></param>
        private void UploadToBlockAssetFolder(DirectoryInfo locationInfo, ContentReference container = null, string basePath = "")
        {
            // Check if current container is null or not, if null then create asset folder for this block
            if (ContentReference.IsNullOrEmpty(container))
            {
                if (ContentReference.IsNullOrEmpty((ApplicationBlock as IContent).ContentLink))
                {
                    // Create temp asset folder
                    // This case happens when user creates new block inside content area
                    var allGlobalAssetFolders = _contentRepository.GetChildren<ContentAssetFolder>(ContentReference.GlobalBlockFolder);
                    var rootTempAssetFolder = allGlobalAssetFolders.FirstOrDefault(c => c.Name.Equals(RootTempAssetFolderName, StringComparison.InvariantCultureIgnoreCase));
                    if (rootTempAssetFolder == null)
                    {
                        rootTempAssetFolder = _contentRepository.GetDefault<ContentAssetFolder>(ContentReference.GlobalBlockFolder);
                        rootTempAssetFolder.Name = RootTempAssetFolderName;

                        _contentRepository.Save(rootTempAssetFolder, SaveAction.Publish, AccessLevel.NoAccess);
                    }

                    var tempAssetFolder = _contentRepository.GetDefault<ContentAssetFolder>(rootTempAssetFolder.ContentLink);
                    tempAssetFolder.Name = Guid.NewGuid().ToString("N");

                    container = _contentRepository.Save(tempAssetFolder, SaveAction.Publish, AccessLevel.NoAccess);

                    // Store asset folder id in block
                    ApplicationBlock.TempAssetFolder = container.ID;
                }
                else
                {
                    container = _contentAssetHelper.GetOrCreateAssetFolder((ApplicationBlock as IContent).ContentLink).ContentLink;
                }

                // Delete all old assets
                _contentRepository.DeleteChildren(container, true, AccessLevel.NoAccess);
            }

            // Loop all files in this folder
            foreach (var fileInfo in locationInfo.GetFiles())
            {
                // Read and upload
                using (var fileStream = fileInfo.OpenRead())
                {
                    var assetFile = SaveAssetFile(fileStream, fileInfo.Name, container);

                    // Update contentId for manifest
                    if (Manifest.Dependencies.Resources != null)
                    {
                        foreach (var resource in Manifest.Dependencies.Resources.Where(r => r.IsLocal))
                        {
                            var filePath = $"{basePath}/{fileInfo.Name}".TrimStart('/');
                            if (filePath.Equals(resource.Path, StringComparison.InvariantCultureIgnoreCase))
                            {
                                resource.ContentId = assetFile.ID;
                            }
                        }
                    }
                }
            }

            // Get all asset folders of current container
            var children = _contentRepository.GetChildren<ContentAssetFolder>(container);

            // Loop all folders in this folder
            foreach (var directoryInfo in locationInfo.GetDirectories())
            {
                // Check if asset folder already exists by name
                var newContainer = children.SingleOrDefault(c => c.Name.Equals(directoryInfo.Name, StringComparison.InvariantCultureIgnoreCase));
                ContentReference newContainerRef;

                // Create new asset folder if it does not exist
                if (newContainer == null)
                {
                    newContainer = _contentRepository.GetDefault<ContentAssetFolder>(container);
                    newContainer.Name = directoryInfo.Name;

                    newContainerRef =
                        _contentRepository.Save(newContainer, SaveAction.Publish, AccessLevel.NoAccess);
                }
                else
                {
                    newContainerRef = newContainer.ContentLink;
                }

                // Append base path to current folder
                var newBasePath = $"{basePath}/{directoryInfo.Name}".TrimStart('/');

                // Recursive uploading files
                UploadToBlockAssetFolder(directoryInfo, newContainerRef, newBasePath);
            }
        }

        /// <summary>
        /// Validate if string is valid json
        /// </summary>
        /// <param name="jsonStr"></param>
        /// <returns></returns>
        private EmbeddableApplicationManifest ConvertToManifestObject(string jsonStr)
        {
            try
            {
                return JsonConvert.DeserializeObject<EmbeddableApplicationManifest>(jsonStr);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Create/replace block asset media
        /// </summary>
        /// <param name="fileStream"></param>
        /// <param name="fileName"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        private ContentReference SaveAssetFile(FileStream fileStream, string fileName, ContentReference container)
        {
            // Get extension of file
            var extension = Path.GetExtension(fileName);

            // Get a suitable MediaData type from extension
            var mediaType = _contentMediaResolver.GetFirstMatching(extension);
            var contentType = _contentTypeRepository.Load(mediaType);

            // Check if file already exists or not
            var children = _contentRepository.GetChildren<MediaData>(container);
            var media = children.FirstOrDefault(c => c.Name.Equals(fileName, StringComparison.InvariantCultureIgnoreCase));

            // If file does not exist, create new one
            if (media == null)
            {
                // Get a new empty file data
                media = _contentRepository.GetDefault<MediaData>(container, contentType.ID);
                media.Name = fileName;
            }
            else
            {
                // If file exist, delete the old one on Azure storage
                _blobFactory.Delete(media.BinaryData.ID);

                // Get a writeable object
                media = media.CreateWritableClone() as MediaData;
            }

            // Create a blob in the binary container
            var blob = _blobFactory.CreateBlob(media.BinaryDataContainer, extension);
            blob.Write(fileStream);

            // Assign blob to media
            media.BinaryData = blob;

            // Publish changes
            return _contentRepository.Save(media, SaveAction.Publish, AccessLevel.NoAccess);
        }
    }
}