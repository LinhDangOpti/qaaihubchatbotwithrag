#nullable enable
using EPiServer;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.QbankApiServices;
using Newtonsoft.Json;
using Qbank.Connector.Core.Utils.Models;
using Qbank.Connector.EpiCore.Models;
using QBankApi.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Qbank.Connector.EpiCore.Extend.Managers;

namespace Ericsson.Website.Initialization
{
    [InitializableModule]
    [ModuleDependency(typeof(FrameworkInitialization))]
    public class CustomQbankInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            EventManager.QBankMediaCreatingEvent += QbankMediaCreatingEvent;
            EventManager.QBankMediaSavingEvent += QbankMediaSavingEvent;
        }

        public void Uninitialize(InitializationEngine context)
        {
            EventManager.QBankMediaCreatingEvent -= QbankMediaCreatingEvent;
            EventManager.QBankMediaSavingEvent -= QbankMediaSavingEvent;
        }

        /// <summary>
        /// Hook onto QBankMediaCreatingEvent event to add more information to the MediaData like hotspots and original width/height.
        /// </summary>
        /// <param name="e"></param>
        private void QbankMediaCreatingEvent(QBankEventArgs e)
        {
            IContentRepository contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            MyQbankMedia myQbankMedia = contentRepository.GetDefault<MyQbankMedia>(e.CurrentMediaFolder);
            e.QBankMedia = myQbankMedia;
        }

        private void QbankMediaSavingEvent(QBankEventArgs e)
        {
            
            // Return void if it's not MyQbankMedia
            if (e.QBankMedia is not MyQbankMedia myQbankMedia)
            {
                return;
            }
            
            // Return void if the media is null or its binary data is null
            if (e.QBankMedia?.BinaryData == null)
            {
                return;
            }
            
            // Return void if the media type is not an image or webp (webp recognized as document)
            if (((e.QBankMedia.MediaType == MediaType.Document 
                 && e.FormatTemplates.FirstOrDefault()?.Extension.Equals("webp", StringComparison.OrdinalIgnoreCase) == true)
                || e.QBankMedia.MediaType == MediaType.Image) == false)
            {
                return;
            }
            
            try
            {
                IQbankApiService qbankApiService = ServiceLocator.Current.GetInstance<IQbankApiService>();
                List<GeometryInfoResponse> qbankGeometries = qbankApiService.GetGeometriesAsync(e.QBankMediaId).GetAwaiter().GetResult();
                FormatTemplate? format = e.FormatTemplates.FirstOrDefault();
                int width = 0;
                int height = 0;
                if (format?.Crop != null)
                {
                    // transform coordinates for cropped image
                    qbankGeometries = qbankGeometries
                       .Where(x => x.Coordinates.Left >= format.Crop.x
                           && x.Coordinates.Left <= format.Crop.x2
                           && x.Coordinates.Top >= format.Crop.y
                           && x.Coordinates.Top <= format.Crop.y2
                       )
                       .Select(x =>
                       {
                           x.Coordinates.Left = (x.Coordinates.Left - format.Crop.x) * format.Crop.AspectRatio;
                           x.Coordinates.Top = (x.Coordinates.Top - format.Crop.y) * format.Crop.AspectRatio;
                           return x;
                       })
                       .ToList();

                    Regex baseSizeRegex = new(@"\d+,\d+]");
                    MatchCollection matches = baseSizeRegex.Matches(format.DownloadTemplate);
                    int[] croppedSizes = matches[1].Value.TrimEnd(']').Split(',').Select(x => Convert.ToInt32(x)).ToArray();
                    width = croppedSizes[0];
                    height = croppedSizes[1];
                    double epsilon = 0.0000001;
                    myQbankMedia.IsCroppedOneOne = Math.Abs(format.Crop.AspectRatio - 1) < epsilon || width == height;
                }
                else
                {
                    var media = qbankApiService.GetQbankMedia(e.QBankMediaId);
                    
                    var actualSizes = MediaHelpers.GetImageDimension(e.QBankMedia.BinaryData);
                    var originalSizes = media.GetOriginalSizes();

                    double aspectRatio = 1;
                    if (originalSizes?.Item1 > 0)
                    {
                        aspectRatio = (double)actualSizes.Item1 / originalSizes.Item1;
                    }

                    // transform coordinates for resized image
                    qbankGeometries = qbankGeometries
                       .Select(x =>
                       {
                           x.Coordinates.Left = x.Coordinates.Left * aspectRatio;
                           x.Coordinates.Top = x.Coordinates.Top * aspectRatio;
                           return x;
                       })
                       .ToList();
                    width = actualSizes.Item1;
                    height = actualSizes.Item2;
                }

                myQbankMedia.Width = width;
                myQbankMedia.Height = height;
                myQbankMedia.GeometriesJson = JsonConvert.SerializeObject(qbankGeometries);
                myQbankMedia.IsAnimated = myQbankMedia.IsAnimatedImage();
            }
            catch (Exception ex)
            {
                ServiceLocator.Current.GetInstance<IWebsiteLogger>()?.Error(ex, "Some errors occurred during QBankMediaSavingEvent.");
            }
        }
    }
}
