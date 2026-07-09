using AutoMapper;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Configuration.Kaltura;
using Ericsson.Configuration.ResponsiveImages;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.ImageHotspots;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.CdnImageResizers;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.QbankApiServices;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Http;
using Qbank.Connector.EpiCore.Extend.Models;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Html helpers for responsive image feature
    /// </summary>
    public static class ResponsiveImageHelpers
    {
        public static readonly int[] FixedResolution = { 375, 700, 900, 1200, 1440, 1920, 3840 };
        
        private static IHttpContextAccessor HttpContextAccessor => ServiceLocator.Current.GetInstance<IHttpContextAccessor>();

        /// <summary>
        /// Render HTML for responsive image with accessibility. It supports screen reader. If accessibility is not needed,
        /// return responsive image without accessibility
        /// </summary>
        /// <param name="content">Current blog & page which inherited from IWebAccessibility</param>
        /// <returns></returns>
        public static IHtmlContent AccessibilityResponsiveImage(this IHtmlHelper helper,
            IWebAccessibility content,
            ContentReference imageLink,
            string imageType,
            bool keepOriginalAspect = false,
            string css = "",
            string title = "",
            string altText = "",      
            string copyRight = "",
            double desktopModifier = 0,
            bool showHotspots = false)
        {
            if (string.IsNullOrEmpty(content.AriaDescribedby))
                return ResponsiveImage(helper, imageLink, imageType, keepOriginalAspect, css, title, altText, copyRight, desktopModifier, showHotspots);
            
            var imageData = GetResponsiveImageData(imageLink, imageType, css, title, altText, copyRight, showHotspots: showHotspots);
            
            var ariaDescribedby = $"img_desc_{imageLink.ID}";
            
            imageData.ARIA = new ARIA
            {
                DescribedBy = ariaDescribedby
            };
            
            var descriptionCssClass = HttpContextAccessor.HttpContext.IsEdge() ? "hidden" : "sr-only";

            var imageMarkup = imageData.GetHtmlMarkup(keepOriginalAspect, showHotspots);

            var markup = new StringBuilder();

            markup.Append(imageMarkup);
            markup.Append($"<div class=\"{descriptionCssClass}\" id=\"{ariaDescribedby}\">{content.AriaDescribedby}</div>");
                
            return helper.Raw(markup.ToString());

        }
        
        /// <summary>
        /// Render responsive image's HTML markup from a <see cref="ContentReference"/> of an image
        /// </summary>
        /// <param name="keepOriginalAspect">If set to true, the original image aspect ratio will be kept (no cropping).</param>
        /// <param name="desktopModifier">Some image only display at 50% or 75% of the default width on desktop view.</param>
        public static IHtmlContent ResponsiveImage(
            this IHtmlHelper helper,
            ContentReference imageLink,
            string imageType,
            bool keepOriginalAspect = false,
            string css = "",
            string title = "",
            string altText = "",
            string copyRight = "",
            double desktopModifier = 0,
            bool showHotspots = false,
            bool showWatermarkIcon = false)
        {
            var imageData = GetResponsiveImageData(imageLink, imageType, css, title, altText, copyRight, showHotspots: showHotspots);
            if (imageData == null)
                return HtmlString.Empty;

            // Some image only display at 50% or 75% of the default width on desktop view.
            imageData.DesktopViewportModifier = desktopModifier;

            return ResponsiveImage(helper, imageData, keepOriginalAspect, showHotspots, showWatermarkIcon: showWatermarkIcon);
        }
        
        public static IHtmlContent ResponsiveImageFixedSizes(
            this IHtmlHelper helper,
            ContentReference imageLink,
            int fixedHeight,
            int fixedWidth,
            bool keepOriginalAspect = false,
            string css = "",
            string title = "",
            string altText = "",
            string copyRight = "",
            double desktopModifier = 0,
            bool showHotspots = false,
            bool showWatermarkIcon = false)
        {
            var imageData = imageLink.GetResponsiveImageData(null, css, title, altText, copyRight, showHotspots: showHotspots);
            if (imageData == null)
            {
                return HtmlString.Empty;
            }

            imageData.ImageType = new ImageTypeElement
            {
                AspectHeight = fixedHeight,
                AspectWidth = fixedWidth,
                FixedHeight = fixedHeight,
                Viewports = new List<ViewportElement>
                {
                    new()
                    {
                        Desktop = true,
                        // by pass all the screen
                        Media = "(min-width: 1px)",
                        Width = fixedWidth,
                    }
                },
                Name = $"fixed-sizes-{fixedHeight}-{fixedWidth}"
            };

            imageData.DesktopViewportModifier = desktopModifier;

            return helper.ResponsiveImage(imageData, keepOriginalAspect, showHotspots, showWatermarkIcon: showWatermarkIcon);
        }

        /// <summary>
        /// Render the responsive image's HTML markup. The Responsive Image Data object passed to this method should have at least the Image reference and Image Type.
        /// </summary>
        /// <param name="keepOriginalAspect">If set to true, the original image aspect ratio will be kept (no cropping).</param>
        public static IHtmlContent ResponsiveImage(this IHtmlHelper helper, ResponsiveImageData imageData, bool keepOriginalAspect = false, bool showHotspots = false, bool showWatermarkIcon = false)
        {
            return helper.Raw(imageData.GetHtmlMarkup(keepOriginalAspect, showHotspots, showWatermarkIcon: showWatermarkIcon));
        }

        /// <summary>
        /// Render the responsive image's html markup to be used by lazysizes bgset library (ls.bgset.min.js) to set css background attribute.
        /// This method must be used inside a div with class = "lazyload".
        /// </summary>
        /// <param name="helper">The helper.</param>
        /// <param name="imageData">The image data.</param>
        /// <param name="keepOriginalAspect">If set to true, the original image aspect ratio will be kept (no cropping).</param>
        /// <returns></returns>
        public static IHtmlContent BackgroundImage(this IHtmlHelper helper, ResponsiveImageData imageData, bool keepOriginalAspect = false)
        {
            return helper.Raw(imageData.GetBackgroundMarkup(keepOriginalAspect));
        }

        public static IHtmlContent BackgroundImageByViewPorts(this IHtmlHelper helper, ResponsiveImageData imageData,
            bool keepOriginalAspect = false)
        {
            var markup = new StringBuilder("data-bgset=\"");

            // Retrieve image's extension
            var extension = Path.GetExtension(imageData.Path).Replace(".", string.Empty);

            // If no viewports or image is not of a resizable type
            if (imageData.ImageType == null || imageData.ImageType.Viewports.Count == 0 ||
                !Global.ResponsiveImage.ResizableImageExtensions.Contains(extension,
                    StringComparer.InvariantCultureIgnoreCase))
            {
                markup.Append(imageData.Path);
                markup.Append("\" data-sizes=\"auto\"");
            }
            else
            {
                var srcSet = new StringBuilder();
                var imageType = imageData.ImageType;
                for (var i = 0; i < imageType.Viewports.Count; i++)
                {
                    var viewport = imageType.Viewports.ElementAt(i);
                    srcSet.Append(
                        $"{FormatImageUrl(imageData, (int)viewport.Width, (int)viewport.Width, imageData.ImageType.FixedHeight, false)}");
                    srcSet.Append($" [{viewport.Media}]");
                    if (i != imageType.Viewports.Count - 1)
                        srcSet.Append($" | ");
                    else
                    {
                        srcSet.Append($" | {imageData.Path}");
                    }
                }

                markup.Append($"{srcSet} \" data-sizes=\"auto\"");
            }

            return helper.Raw(markup.ToString());
        }

        private static string GetAiGeneratedAttribute()
        {
            return "data-ai-generated=true";
        }
        /// <summary>
        ///   <para>Render the image's HTML markup to be used by Picturefill background to set css background image property.</para>
        ///   <para>The object passed to this method should have at least Image reference and Image type</para>
        /// </summary>
        /// <param name="imageData"></param>
        /// <param name="keepOriginalAspect">If set to true, the original image aspect ratio will be kept (no cropping).</param>
        public static string GetBackgroundMarkup(this ResponsiveImageData imageData, bool keepOriginalAspect)
        {
            var markup = new StringBuilder("data-bgset=\"");

            // Retrieve image's extension
            var extension = Path.GetExtension(imageData.Path).Replace(".", string.Empty);

            // If no viewports or image is not of a resizable type
            if (imageData.ImageType == null || imageData.ImageType.Viewports.Count == 0 ||
                !Global.ResponsiveImage.ResizableImageExtensions.Contains(extension, StringComparer.InvariantCultureIgnoreCase))
            {
                markup.Append(imageData.Path);
                markup.Append("\" data-sizes=\"auto\"");
            }
            else
            {
                var srcSet = GenerateSrcset(imageData, imageData.ImageType, keepOriginalAspect, imageData.ImageType.FixedHeight != 0);
                var sizes = GenerateSizes(imageData);
                markup.Append($"{srcSet} \" data-sizes=\"{sizes}\"");
            }

            return markup.ToString();
        }

        /// <summary>
        /// Render the responsive image's HTML markup. The Responsive Image Data object passed to this method should have at least the Image reference and Image Type.
        /// </summary>
        /// <param name="imageData">The responsive image data.</param>
        /// <param name="keepOriginalAspect">If set to true, the original image aspect ratio will be kept (no cropping).</param>
        /// <returns>HTML markup of the responsive image (string type).</returns>
        public static string GetHtmlMarkup(
            this ResponsiveImageData imageData, 
            bool keepOriginalAspect, 
            bool showHotspots = false, 
            bool isLazy = true,
            bool showWatermarkIcon = false)
        {
            if (imageData == null)
                return null;

            var markup = new StringBuilder();

            // Retrieve the image extension
            var extension = Path.GetExtension(imageData.Path).Replace(".", string.Empty);

            // Retrieve natural width and height of image to render a place holder before lazy image loading kick in.
            var naturalWidth = keepOriginalAspect && imageData.OriginalWidth != 0 ? imageData.OriginalWidth : imageData.ImageType.AspectWidth;
            var naturalHeight = keepOriginalAspect && imageData.OriginalHeight != 0 ? imageData.OriginalHeight : imageData.ImageType.AspectHeight;

            string imgId = showHotspots ? $"id_{Guid.NewGuid()}" : string.Empty;

            ResponsiveImgTag imgTag = isLazy ? new LazyResponsiveImgTag() : new ResponsiveImgTag();
            imgTag.ImageTypeElement = imageData.ImageType;
            if (imageData.ImageType == null || imageData.ImageType.Viewports.Count == 0 ||
                !Global.ResponsiveImage.ResizableImageExtensions.Contains(extension, StringComparer.InvariantCultureIgnoreCase))
            {
                imgTag.Id = imgId;
                imgTag.NaturalWidth = naturalWidth;
                imgTag.NaturalHeight = naturalHeight;
                imgTag.Alt = imageData.Alt;
                imgTag.Title = imageData.Title;
                imgTag.ItemProp = imageData.Itemprop;
                imgTag.Src = imageData.Path;
                imgTag.CssClass = imageData.CssClass;
            }
            else
            {
                // We got viewports so we should render responsive images.
                var srcSet = GenerateSrcset(imageData, imageData.ImageType, keepOriginalAspect, imageData.ImageType.FixedHeight != 0);
                var sizes = GenerateSizes(imageData);
                imgTag.Id = imgId;
                imgTag.NaturalWidth = naturalWidth;
                imgTag.NaturalHeight = naturalHeight;
                imgTag.Alt = imageData.Alt;
                imgTag.Title = imageData.Title;
                imgTag.ItemProp = imageData.Itemprop;
                imgTag.SrcSet = srcSet;
                imgTag.Sizes = sizes;
                imgTag.Src = imageData.Path;
                imgTag.CssClass = imageData.CssClass;
            }

            imgTag.AriaDescribedBy = imageData.ARIA != null && !string.IsNullOrEmpty(imageData.ARIA.DescribedBy) ? imageData.ARIA.DescribedBy : string.Empty;
            // Set the IsAnimated flag
            imgTag.IsAnimated = imageData.IsAnimated;
            
            imgTag.IsAiGenerated = showWatermarkIcon && imageData.IsAiGenerated;

            // Append markup
            markup.Append(imgTag.ToHtmlString());

            // If we have attribution information we will render that tag. Otherwise we don´t want to show it.
            if (!string.IsNullOrWhiteSpace(imageData.Copyright))
            {
                markup.Append($"<div class=\"attribution\">{imageData.Copyright}</div>");
            }

            if (showHotspots)
            {
                StringBuilder hotspotsMarkup = new StringBuilder(string.Empty);
                foreach (HotspotInfoViewModel item in imageData.HotspotInfoViewModels)
                {
                    string encodedGeometries = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(item, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() })));
                    hotspotsMarkup.Append($@"<div class='hotspot-data' style='display: none!important;' data-hotspot-target='#{imgId}'>{encodedGeometries}</div>");
                }

                markup.Append(hotspotsMarkup);
            }

            return markup.ToString();
        }

        public static string GetHtmlMarkup(string imgLink, string imgAlt, string imgTitle, string responsiveImageType = Global.ResponsiveImageTypes.ListPage, bool isLazy = true)
        {
            ResponsiveImageSection responsiveImageConfig = ServiceLocator.Current.GetInstance<ResponsiveImageSection>();
            ImageTypeElement imageType = responsiveImageConfig.ImageTypes.FirstOrDefault(imgType => imgType.Name == responsiveImageType);
            return BuildHtmlMarkupCommon(imgLink, imgAlt, imgTitle, imageType, isLazy);
        }

        private static string BuildHtmlMarkupCommon(string imgLink, string imgAlt, string imgTitle, ImageTypeElement imageType, bool isLazy = true, bool isResponsiveImage = true)
        {
            var htmlMarkup = new StringBuilder();
            var srcSet = string.Empty;
            var sizes = string.Empty;
            ResponsiveImgTag imgData = isLazy ? new LazyResponsiveImgTag() : new ResponsiveImgTag();
            imgData.ImageTypeElement = imageType;
            if (imageType == null || imageType.Viewports.Count == 0)
            {
                imgData.NaturalWidth = 16;
                imgData.NaturalHeight = 9;
                imgData.Alt = imgAlt;
                imgData.Title = imgTitle;
                imgData.Src = imgLink;
                htmlMarkup.Append(imgData.ToHtmlString());
            }
            else
            {
                ICdnImageResizer imageResizer = ServiceLocator.Current.GetInstance<ICdnImageResizer>();
                if (isResponsiveImage)
                {
                    srcSet = string.Join(", ", FixedResolution.Select(fixedSize => $"{imageResizer.ResizeByWidth(imgLink, fixedSize)} {fixedSize}w"));
                    sizes = string.Join(", ", imageType.Viewports.Select(viewport => $"{viewport.Media} {viewport.Width}vw"));
                }

                imgData.NaturalWidth = 16;
                imgData.NaturalHeight = 9;
                imgData.Alt = imgAlt;
                imgData.Title = imgTitle;
                imgData.SrcSet = srcSet;
                imgData.Sizes = sizes;
                imgData.Src = imgLink;
                htmlMarkup.Append(imgData.ToHtmlString());
            }

            return htmlMarkup.ToString();
        }

        /// <summary>
        /// Render the responsive image's HTML markup for product page
        /// </summary>
        /// <returns>HTML markup of the responsive image (string type).</returns>
        public static string GetHtmlMarkupProductPage(string imgLink, string imgAlt, string imageType = Global.ResponsiveImageTypes.ListPage, string css = "", bool isResponsiveImage = true)
        {
            // transform url
            if (!string.IsNullOrEmpty(imgLink) && imgLink.Contains(Global.SourceAsset))
            {
                imgLink = imgLink.Replace(Global.SourceAsset, Global.Main);
            }

            // Load image type configs for listing image
            ResponsiveImageSection responsiveImageConfig = ServiceLocator.Current.GetInstance<ResponsiveImageSection>();
            ImageTypeElement imageTypeEl = responsiveImageConfig.ImageTypes.FirstOrDefault(imgType => imgType.Name == imageType);
            return BuildHtmlMarkupCommon(imgLink, imgAlt, imgAlt, imageTypeEl, isResponsiveImage: isResponsiveImage);
        }

        /// <summary>Generate the srcset value for a specified image and a responsive image type</summary>
        /// <param name="imageData">The image data.</param>
        /// <param name="imageType">The responsive image type defined in web.config</param>
        /// <param name="keepOriginalAspect">If set to true, the original image aspect ratio will be kept (no cropping).</param>
        /// <param name="isFixedHeight">If set to true, the height of the image is fixed (eg: Hero image)</param>
        /// <returns></returns>
        private static string GenerateSrcset(ResponsiveImageData imageData, ImageTypeElement imageType, bool keepOriginalAspect, bool isFixedHeight)
        {
            if (isFixedHeight)
            {
                var srcSet = new StringBuilder();
                for (var i = 0; i < imageType.Viewports.Count; i++)
                {
                    var viewport = imageType.Viewports.ElementAt(i);
                    srcSet.Append($"{FormatImageUrl(imageData, (int)viewport.Width, (int)viewport.Width, imageType.FixedHeight, keepOriginalAspect)}");
                    // If high DPI image is possible, generate an image with 2x resolution
                    if (imageData.OriginalWidth >= (int)viewport.Width * 2 && imageData.OriginalHeight >= imageType.FixedHeight * 2)
                        srcSet.Append($", {FormatImageUrl(imageData, (int)viewport.Width, (int)viewport.Width, imageType.FixedHeight, keepOriginalAspect, true)} 2x");
                    srcSet.Append($" [{viewport.Media}]");
                    if (i != imageType.Viewports.Count - 1)
                        srcSet.Append($" | ");
                    else
                    {
                        srcSet.Append($" | {imageData.Path}");
                    }
                }

                return srcSet.ToString();
            }

            IEnumerable<string> srcsets = FixedResolution.Select(fixedWidth => $"{FormatImageUrl(imageData, fixedWidth, imageType.AspectWidth, imageType.AspectHeight, keepOriginalAspect)} {fixedWidth}w");
            return string.Join(", ", srcsets);
        }

        /// <summary>Generates the data-sizes attribute for responsive image.</summary>
        /// <param name="imageData">The image data.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        private static string GenerateSizes(ResponsiveImageData imageData)
        {
            var cultureInfo = new CultureInfo("en-US");
            if (imageData.ImageType.FixedHeight == 0)
            {
                var sizes = new StringBuilder();
                for (var i = 0; i < imageData.ImageType.Viewports.Count; i++)
                {
                    var viewport = imageData.ImageType.Viewports.ElementAt(i);
                    if (imageData.DesktopViewportModifier != 0 && viewport.Desktop)
                    {
                        // must convert to "en-Us" culture info for valid sizes attributes
                        // In some languages, it shows" 37,5vw" instead of "37.5vw" so browser can not understand
                        var definedSizes = (viewport.Width * imageData.DesktopViewportModifier).ToString(cultureInfo);
                        sizes.Append($"{viewport.Media} {definedSizes}vw");
                    }
                    else
                    {
                        sizes.Append($"{viewport.Media} {viewport.Width}vw");
                    }
                    if (i != imageData.ImageType.Viewports.Count - 1)
                        sizes.Append(", ");
                }

                return sizes.ToString();
            }

            // Fixed height image has data-sizes set to "auto"
            return "auto";
        }

        /// <summary>Generate the image url for requested width.</summary>
        /// <param name="imageData">The image data.</param>
        /// <param name="width">The requested image's width.</param>
        /// <param name="aspectWidth">The aspect width of the requested image (eg: 16).</param>
        /// <param name="aspectHeight">The aspect height of the requested image (eg: 9).</param>
        /// <param name="keepOriginalAspect">if set to <c>true</c> keep the original image's aspect ratio.</param>
        /// <param name="isHdpi">if set to <c>true</c> the image is generated for high pixel density device (2x).</param>
        /// <returns>
        ///   <br />
        /// </returns>
        public static string FormatImageUrl(
            ResponsiveImageData imageData,
            int width,
            int aspectWidth,
            int aspectHeight,
            bool keepOriginalAspect,
            bool isHdpi = false)
        {
            var imageResizer = ServiceLocator.Current.GetInstance<ICdnImageResizer>();
            return imageResizer.FormatImageUrl(imageData, width, aspectWidth, aspectHeight, keepOriginalAspect, isHdpi);
        }
        
        /// <summary>
        /// Generate scale image by specific width, keep origin image ratio
        /// </summary>
        /// <param name="imageData">The image data.</param>
        /// <param name="width">Resize width.</param>
        /// <returns></returns>
        public static string GetResizeImageUrlByWidth(
            ResponsiveImageData imageData,
            int width)
        {
            if (imageData.OriginalHeight == 0 || imageData.OriginalWidth == 0)
            {
                return imageData.Path;
            }

            var originalRatio = (decimal) imageData.OriginalWidth / imageData.OriginalHeight;
            var resizeHeight = (int) (width / originalRatio);
            return FormatImageUrl(imageData, width, width, resizeHeight, true);
        }

        /// <summary>
        ///   <para>Calculate the cropping coordinates to ensure image's aspect ration is the same with the viewport's aspect ratio.</para>
        ///   <para>This method is only used when the original image has at least one dimension smaller than corresponding viewport's dimension.</para>
        /// </summary>
        /// <param name="imageData">The responsive image data object</param>
        /// <param name="requestedWidth">The requested width for the image</param>
        /// <param name="requestedHeight">The requested height for the image</param>
        /// <param name="originalRatio">The original image's aspect ratio</param>
        /// <param name="viewportRatio">The viewport's aspect ratio</param>
        /// <param name="isHdpi">True if the image is high definition (2x).</param>
        private static Tuple<int, int, int, int> CalculateCroppingCoordinate(ResponsiveImageData imageData,
            int requestedWidth, int requestedHeight, decimal originalRatio, decimal viewportRatio, bool isHdpi)
        {
            if (imageData.OriginalWidth < requestedWidth || imageData.OriginalHeight < requestedHeight)
            {
                if (originalRatio > viewportRatio)
                {
                    // Image original ratio is greater than viewport ratio => we need to crop X axis
                    var baseHeight = imageData.OriginalHeight >= requestedHeight
                        ? requestedHeight
                        : imageData.OriginalHeight;
                    return new Tuple<int, int, int, int>(0, 0, (int)Math.Ceiling(baseHeight * viewportRatio), baseHeight);
                }

                if (originalRatio < viewportRatio)
                {
                    // Image original ratio is smaller than viewport ratio => we need to crop Y axis
                    var baseWidth = imageData.OriginalWidth >= requestedWidth
                        ? requestedWidth
                        : imageData.OriginalWidth;

                    return new Tuple<int, int, int, int>(0, 0, baseWidth, (int)Math.Ceiling(baseWidth / viewportRatio));
                }

                // If image's aspect ratio equal view port ratio, then image doesn't need cropping
                return null;
            }

            if (isHdpi)
            {
                return new Tuple<int, int, int, int>(0, 0, requestedWidth * 2, requestedHeight * 2);
            }
            return new Tuple<int, int, int, int>(0, 0, requestedWidth, requestedHeight);
        }

        /// <summary>
        /// Sets the view ports of the Responsive Image Data (determined by Image Type) and the url to the actual image in CMS.
        /// </summary>
        /// <param name="imageData">The image data.</param>
        /// <param name="extension">The image file's extension</param>
        private static void SetViewportsAndUrl(ResponsiveImageData imageData, string extension)
        {
            if (imageData.ImageType == null)
            {
                ResponsiveImageSection responsiveImageConfig = ServiceLocator.Current.GetInstance<ResponsiveImageSection>();
                imageData.ImageType = (from ImageTypeElement s in responsiveImageConfig.ImageTypes
                                       where s.Name == imageData.ImageTypeName
                                       select s).FirstOrDefault();
            }

            if (!Global.ResponsiveImage.ResizableImageExtensions.Contains(extension,
                StringComparer.InvariantCultureIgnoreCase))
                return;

            // Try to set original width and height if they're not exist
            if (imageData.OriginalWidth == 0 || imageData.OriginalHeight == 0)
            {
                SetOriginalWidthAndHeight(imageData);
            }
        }

        /// <summary>Sets the original width and height of the image</summary>
        /// <param name="imageData">The image data.</param>
        private static void SetOriginalWidthAndHeight(ResponsiveImageData imageData)
        {
            // Read original width and height from content if it is not available
            if (ContentReference.IsNullOrEmpty(imageData.Image))
                return;

            ContentLocator contentLocator = ServiceLocator.Current.GetInstance<ContentLocator>();
            var media = contentLocator.GetContentData<MediaData>(imageData.Image);

            if (media == null)
                return;

            var (item1, item2) = media.ReadOriginalWidthAndHeight();
            imageData.OriginalWidth = item1;
            imageData.OriginalHeight = item2;
        }

        private static Tuple<int, int> ReadOriginalWidthAndHeight(this MediaData mediaContent)
        {
            if (mediaContent == null)
                return null;

            var width = mediaContent.GetPropertyValue<int>("Width");
            var height = mediaContent.GetPropertyValue<int>("Height");

            try
            {
                // If width and height are still zero, retrieve it from the actual binary data
                if (width == 0 || height == 0)
                {
                    return MediaHelpers.GetImageDimension(mediaContent.BinaryData);
                }
            }
            catch (Exception e)
            {
                IWebsiteLogger logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
                logger.Error(e, $"Cannot get image dimension for image: {mediaContent.ContentLink.ID}");
            }

            return new Tuple<int, int>(width, height);
        }

        /// <summary>
        /// Return a ResponsiveImageData from a ContentReference of an Image
        /// </summary>
        public static ResponsiveImageData GetResponsiveImageData(
            this ContentReference contentLink,
            string imageType,
            string css = "",
            string title = "",
            string altText = "",
            string copyRight = "",
            ContentReference fallbackImage = null,
            bool showHotspots = false)
        {
            if (ContentReference.IsNullOrEmpty(contentLink))
                return null;

            var cacheKey = $"GetResponsiveImageData_Image:{contentLink.ID}_ImageType:{imageType}_ShowHotspots:{showHotspots}";
            if (!ContentReference.IsNullOrEmpty(fallbackImage))
            {
                cacheKey += $"_FallbackImage:{fallbackImage.ID}";
            }

            ICdnSwitcher cdnSwitcher = ServiceLocator.Current.GetRequiredService<ICdnSwitcher>();
            cacheKey = cdnSwitcher.BuildCacheKey(cacheKey);

            IWebsiteCache cache = ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();
            ResponsiveImageData responsiveImageData = cache.Get(cacheKey) as ResponsiveImageData;
            if (responsiveImageData == null)
            {
                IContentLoader contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
                if (!contentLoader.TryGet<MediaData>(contentLink, out var media))
                {
                    // If main image does not exist in blob storage, revert to fallback image
                    contentLoader.TryGet(fallbackImage, out media);
                }

                if (media == null)
                {
                    return null;
                }

                responsiveImageData = GetResponsiveImageData(media, imageType, showHotspots: showHotspots);
                cache.Insert(cacheKey, responsiveImageData,
                    cache.GetCacheEvictionPolicy(new[] { contentLink, fallbackImage }));
            }

            // Set all strings into the responsive image data
            if (!string.IsNullOrWhiteSpace(css))
            {
                responsiveImageData.CssClass = css;
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                responsiveImageData.Title = title;
            }

            if (!string.IsNullOrEmpty(altText))
            {
                responsiveImageData.Alt = altText;
            }

            if (!string.IsNullOrWhiteSpace(copyRight))
            {
                responsiveImageData.Copyright = copyRight;
            }

            var extension = Path.GetExtension(responsiveImageData.Path).Replace(".", string.Empty);
            // Populate viewports and media url for current image
            SetViewportsAndUrl(responsiveImageData, extension);

            return responsiveImageData;
        }

        public static ResponsiveImageData GetResponsiveImageData(
            this MediaData mediaContent,
            string imageType,
            string css = "",
            string title = "",
            string altText = "",
            string copyRight = "",
            bool showHotspots = false)
        {
            if (mediaContent == null)
                return null;

            // Generate media url in view mode.
            UrlResolver urlResolver = ServiceLocator.Current.GetInstance<UrlResolver>();
            var imagePath = urlResolver.GetUrl(mediaContent.ContentLink, mediaContent.Language.Name, new VirtualPathArguments
            {
                ContextMode = ContextMode.Default
            });

            var originalWidth = mediaContent.GetPropertyValue<int>("Width");
            var originalHeight = mediaContent.GetPropertyValue<int>("Height");

            // NOTE-IMPORTANT: suppose that images have Copyright property
            if (string.IsNullOrWhiteSpace(copyRight))
            {
                copyRight = mediaContent.GetPropertyValue<string>("Copyright");
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                title = mediaContent.GetPropertyValue<string>("Title");
            }

            if (string.IsNullOrWhiteSpace(altText))
            {
                altText = mediaContent.GetPropertyValue<string>("Description");
            }

            var responsiveImageData = new ResponsiveImageData
            {
                Path = imagePath,
                ImageTypeName = imageType,
                CssClass = css,
                Title = title,
                Alt = altText,
                Image = mediaContent.ContentLink,
                Copyright = copyRight,
                OriginalWidth = originalWidth,
                OriginalHeight = originalHeight,
            };

            if (mediaContent is MyQbankMedia myQbankMedia)
            {
                // Add hotspot data to image
                if (showHotspots && !string.IsNullOrWhiteSpace(myQbankMedia.GeometriesJson))
                {
                    IMapper mapper = ServiceLocator.Current.GetInstance<IMapper>();
                    KalturaSection kalturaConfig = ServiceLocator.Current.GetInstance<KalturaSection>();
                    var settingsRepository = ServiceLocator.Current.GetInstance<ISettingRepository>();
                    var uiConfId = int.Parse(settingsRepository.SiteSettings.EnabledVideoPlayer);
                    responsiveImageData.HotspotInfoViewModels = JsonConvert.DeserializeObject<HashSet<GeometryInfoResponse>>(myQbankMedia.GeometriesJson)
                        .Select(x =>
                        {
                            HotspotInfoViewModel vm = mapper.Map<HotspotInfoViewModel>(x);
                            // Render responsive img tag markup
                            vm.Definitions.MediaHtmlMarkups = x.Definitions.Medias.Select(url =>
                                    GetHtmlMarkup(new Uri(url).AbsoluteUri, x.Definitions.AltText, x.Definitions.AltText))
                                .ToList();

                            // Convert coordinates to percentages to support responsiveness
                            vm.Coordinates.Left = Math.Round(x.Coordinates.Left * 100 / originalWidth, 2);
                            vm.Coordinates.Top = Math.Round(x.Coordinates.Top * 100 / originalHeight, 2);

                            // add video data
                            if (!string.IsNullOrWhiteSpace(x.Definitions.KalturaVideoId))
                            {
                                vm.Definitions.VideoData = new HotspotVideoDataViewModel(
                                    x.Definitions.KalturaVideoId,
                                    kalturaConfig.PartnerId,
                                    uiConfId);
                            }

                            return vm;
                        })
                        .ToList();
                }

                // Set is animated to responsive image data
                responsiveImageData.IsAnimated = myQbankMedia.IsAnimated;
                responsiveImageData.IsAiGenerated = myQbankMedia.HasAiTags();
            }
            else if (mediaContent is QBankMedia qBankMedia)
            {
                var isAnimated = qBankMedia.Property["IsAnimated"]?.Value;
                responsiveImageData.IsAnimated = isAnimated != null && Convert.ToBoolean(isAnimated);
                responsiveImageData.IsAiGenerated = qBankMedia.HasAiTags();
            }

            return responsiveImageData;
        }

        /// <summary>
        /// Gets the type of the responsive image template by image's unit width (bootstrap).
        /// </summary>
        /// <param name="width">The width.</param>
        /// <returns></returns>
        public static string GetResponsiveImageTemplateByUnitWidth(int width)
        {
            var widthPercent = width * 100 / 12;
            return $"image-wide-{widthPercent}";
        }
    }
}