using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.QRCodeGeneratingServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Net;
using SixLabors.ImageSharp.Formats.Png;
using Image = SixLabors.ImageSharp.Image;

namespace Ericsson.Website.Controllers
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("qr-code-generator")]
    public class QRCodeGeneratorController : Controller
    {
        private readonly IQRCodeGeneratingService _qRCodeGeneratingService;
        private readonly IContentLoader _contentLoader;
        private readonly IWebsiteLogger _logger;

        public QRCodeGeneratorController(
            IQRCodeGeneratingService qRCodeGeneratingService,
            IContentLoader contentLoader,
            IWebsiteLogger logger)
        {
            _qRCodeGeneratingService = qRCodeGeneratingService;
            _contentLoader = contentLoader;
            _logger = logger;
        }

        [Route("get-for-asset")]
        [HttpGet]
        public ActionResult GetCodeForAsset(string complexReference, string downloadFileName)
        {
            MediaData mediaData = _contentLoader.Get<MediaData>(new ContentReference(complexReference));
            if (mediaData == null)
            {
                return new NotFoundResult();
            }

            byte[] qrCodeAsBitmapByteArr = _qRCodeGeneratingService.GenerateBitmapByte(mediaData.ContentLink.GetPublicUri());

            if (qrCodeAsBitmapByteArr == null)
            {
                return new NotFoundResult();
            }

            MemoryStream memoryStream = new MemoryStream();

            using (Image image = Image.Load(qrCodeAsBitmapByteArr))
            {
                image.Save(memoryStream, new PngEncoder());
            }

            Response.Headers.Add("Content-Disposition", $"inline; filename={Path.GetFileNameWithoutExtension(WebUtility.UrlEncode(downloadFileName)) + ".png"}");
            return File(memoryStream.ToArray(), "image/png");
        }
    }
}