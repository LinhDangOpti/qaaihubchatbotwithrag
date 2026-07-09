using Ericsson.Core.Models.ViewModels;
using System;

namespace Ericsson.Core.Services.Interfaces.CdnImageResizers
{
    public interface ICdnImageResizer
    {
        string ResizeByWidth(string imgLink, int sizeInPixel);
        string FormatImageUrl(ResponsiveImageData imageData, int width, int aspectWidth, int aspectHeight, bool keepOriginalAspect, bool isHdpi);

        /// <summary>
        /// Sometimes you need to get the original uri instead of the one with cropping parameters. e.g: when purging cdn cache.
        /// </summary>
        /// <param name="imageUri"></param>
        /// <returns></returns>
        Uri GetOriginalUri(ICdnUri imageUri);
    }
}