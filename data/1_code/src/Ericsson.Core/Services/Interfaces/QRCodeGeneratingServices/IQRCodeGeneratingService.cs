using System;
using System.Drawing;

namespace Ericsson.Core.Services.Interfaces.QRCodeGeneratingServices
{
    public interface IQRCodeGeneratingService
    {
        /// <summary>
        /// Generate a QR code with link type for absolute uri.
        /// </summary>
        /// <param name="uri"></param>
        /// <returns></returns>
        byte[] GenerateBitmapByte(Uri uri);
    }
}