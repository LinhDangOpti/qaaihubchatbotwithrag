using System.Drawing;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Tests.Helpers
{
    public class ImageDecoderExtensionsTests
    {
        [Test]
        public void GetDimensions_WithValidBmpImage_ReturnsCorrectSize()
        {
            int expectedWidth = 100;
            int expectedHeight = 200;
            using (Stream bmpStream = CreateMockBmpStream(expectedWidth, expectedHeight))
            {
                Size result = ImageDecoderExtensions.GetDimensions(bmpStream);
                Assert.That(result.Width, Is.EqualTo(expectedWidth));
                Assert.That(result.Height, Is.EqualTo(expectedHeight));
            }
        }

        [Test]
        public void GetDimensions_WithInvalidImage_ThrowsException()
        {
            using Stream invalidStream = CreateInvalidImageStream();
            Assert.Throws<ArgumentException>(() => ImageDecoderExtensions.GetDimensions(invalidStream));
        }

        private Stream CreateMockBmpStream(int width, int height)
        {
            byte[] bmpHeader = new byte[26];// 
            bmpHeader[0] = 0x42;// 'B'
            bmpHeader[1] = 0x4D;// 'M'

            BitConverter.GetBytes(width).CopyTo(bmpHeader, 18);
            BitConverter.GetBytes(height).CopyTo(bmpHeader, 22);

            return new MemoryStream(bmpHeader);
        }
        private Stream CreateInvalidImageStream()
        {
            byte[] invalidBytes = new byte[10];
            return new MemoryStream(invalidBytes);
        }

    }
}