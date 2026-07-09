using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.QRCodeGeneratingServices;
using QRCoder;
using System;
using System.Drawing;

namespace Ericsson.Core.Services.Implementations
{
    public class QRCodeGeneratingService : IQRCodeGeneratingService
    {
        private readonly IWebsiteLogger _logger;

        public QRCodeGeneratingService(IWebsiteLogger logger)
        {
            _logger = logger;
        }

        public byte[] GenerateBitmapByte(Uri uri)
        {
            if (uri == null)
            {
                return null;
            }

            try
            {
                PayloadGenerator.Url generator = new PayloadGenerator.Url(uri.AbsoluteUri);
                string payload = generator.ToString();
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
                BitmapByteQRCode qrCode = new BitmapByteQRCode(qrCodeData);
                return qrCode.GetGraphic(10);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"[QRCodeGeneratingService.GenerateBitmap] Could not generate qr code for this content: '{uri}'.");
            }

            return null;
        }
    }
}
