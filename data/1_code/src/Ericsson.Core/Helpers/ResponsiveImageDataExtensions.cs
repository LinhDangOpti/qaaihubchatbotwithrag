using Ericsson.Core.Models.ViewModels;
using System;

namespace Ericsson.Core.Helpers
{
    public static class ResponsiveImageDataExtensions
    {
        public static ResponsiveImageCroppingCoordinate CalculateCroppingCoordinate(
            this ResponsiveImageData imageData,
            int requestedWidth,
            int requestedHeight,
            decimal originalRatio,
            decimal viewportRatio,
            bool isHdpi)
        {
            if (imageData == null)
            {
                return null;
            }

            if (imageData.OriginalWidth < requestedWidth || imageData.OriginalHeight < requestedHeight)
            {
                if (originalRatio > viewportRatio)
                {
                    // Image original ratio is greater than viewport ratio => we need to crop X axis
                    var baseHeight = imageData.OriginalHeight >= requestedHeight
                        ? requestedHeight
                        : imageData.OriginalHeight;
                    return new ResponsiveImageCroppingCoordinate(0, 0, (int)Math.Ceiling(baseHeight * viewportRatio), baseHeight);
                }

                if (originalRatio < viewportRatio)
                {
                    // Image original ratio is smaller than viewport ratio => we need to crop Y axis
                    var baseWidth = imageData.OriginalWidth >= requestedWidth
                        ? requestedWidth
                        : imageData.OriginalWidth;

                    return new ResponsiveImageCroppingCoordinate(0, 0, baseWidth, (int)Math.Ceiling(baseWidth / viewportRatio));
                }

                // If image's aspect ratio equal view port ratio, then image doesn't need cropping
                return null;
            }

            if (isHdpi)
            {
                return new ResponsiveImageCroppingCoordinate(0, 0, requestedWidth * 2, requestedHeight * 2);
            }

            return new ResponsiveImageCroppingCoordinate(0, 0, requestedWidth, requestedHeight);
        }
    }

    public sealed class ResponsiveImageCroppingCoordinate
    {
        public ResponsiveImageCroppingCoordinate(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }
}