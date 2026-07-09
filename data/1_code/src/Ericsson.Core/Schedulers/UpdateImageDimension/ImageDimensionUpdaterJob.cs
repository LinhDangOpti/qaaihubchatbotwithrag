using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Find.Cms;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading;
using Ericsson.Core.Services.Interfaces.Logging;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Schedulers.UpdateImageDimension
{
    /// <summary>
    /// Schedule job to update image's dimension. This schedule job should run only if there are existing images without dimension (width & height) properties. Otherwise, the newly uploaded images always have width and height set through save event.
    /// </summary>
    /// <seealso cref="EPiServer.Scheduler.ScheduledJobBase" />
    [ScheduledPlugIn(DisplayName = "Image dimension updater",
        LanguagePath = "/admin/databasejob/imagedimensionupdater",
        Description =
        "Update existing image dimension if the dimension properties haven't been populated.",
        SortIndex = 1, IntervalType = ScheduledIntervalType.Days, IntervalLength = 1, DefaultEnabled = false)]
    public class ImageDimensionUpdaterJob : ScheduledJobBase
    {
        private readonly IContentRepository _contentRepository;
        private readonly ContentAssetHelper _contentAssetHelper;
        private readonly IWebsiteLogger _logger;

        private readonly CancellationTokenSource _cancellationTokenSource;

        private ConcurrentQueue<string> _updatedImages;
        private ConcurrentQueue<string> _errorImages;

        public ImageDimensionUpdaterJob()
        {
            IsStoppable = true;
            _cancellationTokenSource = new CancellationTokenSource();
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _contentAssetHelper = ServiceLocator.Current.GetInstance<ContentAssetHelper>();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();

            _updatedImages = new ConcurrentQueue<string>();
            _errorImages = new ConcurrentQueue<string>();
        }

        /// <summary>
        /// Execute the job
        /// </summary>
        /// <returns></returns>
        public override string Execute()
        {
            OnStatusChanged("Starting update image dimension");

            // Process global asset
            OnStatusChanged("Starting update image in global assets");

            if (ContentReference.GlobalBlockFolder != null &&
                ContentReference.GlobalBlockFolder != ContentReference.EmptyReference)
            {
                UpdateImageDimension(ContentReference.GlobalBlockFolder);
            }

            // Process site asset
            OnStatusChanged("Starting update image in site assets");
            if (ContentReference.SiteBlockFolder != null &&
                ContentReference.SiteBlockFolder != ContentReference.EmptyReference)
            {
                UpdateImageDimension(ContentReference.SiteBlockFolder);
            }

            // Process page tree
            OnStatusChanged("Starting update image in page's asset folders");
            if (ContentReference.RootPage != null && ContentReference.RootPage != ContentReference.EmptyReference)
            {
                UpdateImageDimension(ContentReference.RootPage);
            }

            var resultMessage = GetJobResultMessage();

            return resultMessage;
        }

        /// <summary>
        /// Updates the image dimension of all images below the container. This is a recursive method.
        /// </summary>
        /// <param name="container">The container.</param>
        private void UpdateImageDimension(ContentReference container)
        {
            OnStatusChanged($"Starting update image in folder ID: {container.ID}");

            // Periodically check for cancel signal
            if (_cancellationTokenSource.IsCancellationRequested)
                return;

            try
            {
                // Wrapped whole block in try-catch as the migrated database might contains old types and the call to ContentRepository.GetChildren() could throw EPiServerException or InvalidOperationException
                var children = _contentRepository.GetChildren<IContent>(container);

                foreach (var child in children)
                {
                    // Periodically check for cancel signal
                    if (_cancellationTokenSource.IsCancellationRequested)
                        return;

                    if (child is ImageFile || child is QBankMedia)
                    {
                        // Only update if the dimension properties have not been set
                        if (child.Property["Width"] != null && (child.Property["Width"].Value == null || (int)child.Property["Width"].Value == 0))
                        {
                            try
                            {
                                var mediaData = (MediaData)child;
                                var extension = mediaData.SearchFileExtension();
                                // Check if image is of resizable type.
                                if (Global.ResponsiveImage.ResizableImageExtensions.Contains(extension, StringComparer.InvariantCultureIgnoreCase))
                                {
                                    var clone =
                                        (MediaData)mediaData.CreateWritableClone();

                                    var dimension = MediaHelpers.GetImageDimension(mediaData.BinaryData);
                                    clone.Property["Width"].Value = dimension.Item1;

                                    if (clone.Property["Height"] != null)
                                        clone.Property["Height"].Value = dimension.Item2;

                                    _contentRepository.Save(clone, SaveAction.Publish, AccessLevel.NoAccess);
                                    _updatedImages.Enqueue(child.ContentLink.ID.ToString());
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.Error(ex);
                                _errorImages.Enqueue(child.ContentLink.ID.ToString());
                            }
                        }
                    }
                    else if (child is ContentAssetFolder assetFolder)
                    {
                        UpdateImageDimension(assetFolder.ContentLink);
                    }
                    else if (child is BlockData || child is PageData)
                    {
                        // In case the child is block or page, we need to update image in its content asset folder, and all of its child pages (if it is a page)
                        var contentAssetFolder = _contentAssetHelper.GetOrCreateAssetFolder(child.ContentLink);
                        UpdateImageDimension(contentAssetFolder.ContentLink);
                        UpdateImageDimension(child.ContentLink);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.Error(exception);
            }
        }

        /// <summary>
        /// Stop the job
        /// </summary>
        public override void Stop()
        {
            OnStatusChanged("Image dimension updater execution was canceled");
            _cancellationTokenSource.Cancel();
            base.Stop();
        }

        /// <summary>
        /// Gets the job result message.
        /// </summary>
        /// <returns></returns>
        private string GetJobResultMessage()
        {
            var resultMessage = new StringBuilder("Job execution completed <br/>");
            resultMessage.Append(_updatedImages.Any()
                ? $"Updated images: {_updatedImages.Aggregate((s1, s2) => s1 + ", " + s2)} <br />"
                : "No image updated <br />");

            if (_errorImages.Any())
                resultMessage.Append($"Failed to update: {_errorImages.Aggregate((s1, s2) => s1 + ", " + s2)} <br />");

            return resultMessage.ToString();
        }
    }
}