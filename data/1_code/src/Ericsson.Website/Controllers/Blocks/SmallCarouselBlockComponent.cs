using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using EPiServer;
using EPiServer.Web.Mvc.Html;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks;
using Microsoft.AspNetCore.Mvc;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Website.Controllers.Blocks;

public class SmallCarouselBlockComponent(UrlResolver urlResolver)
    : AsyncBlockComponentBase<SmallCarouselBlock>
{
    protected override Task<IViewComponentResult> InvokeComponentAsync(SmallCarouselBlock currentContent)
    {
        var model = new SmallCarouselBlockViewModel();
        if (currentContent.Tiles.Any())
        {
            foreach (var tile in currentContent.Tiles)
            {
                var tileViewModel = new SmallCarouselTileViewModel(tile)
                {
                    Date = tile.Date?.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture),
                    Url = urlResolver.GetUrl(tile.Link.ToString()),
                    ContentType = string.IsNullOrEmpty(tile.OverrideContentType) ? tile.ContentType : tile.OverrideContentType,
                };
                
                // Set tile image
                if (tile.Image != null)
                {
                    tileViewModel.ImageContentLink = tile.Image;
                    tileViewModel.ImageAltText = tile.ImageAltText;
                }
                // Get image from linked content if no image is set
                else
                {
                    var linkedContent = urlResolver.Route(new UrlBuilder(tile.Link));
                    if (linkedContent is not PublicContentPage publicContentPage) continue;
                    var extendedImageReference = publicContentPage.GetListingImageWithFallback();
                    if (extendedImageReference == null) continue;
                    tileViewModel.ImageContentLink = extendedImageReference.ContentLink;
                    tileViewModel.ImageAltText = extendedImageReference.AltText;
                }

                model.Tiles.Add(tileViewModel);
            }
        }

        return base.ViewComponentResultAsync(currentContent, model);
    }
}