using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.ProductPageComponents;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EPiServer.Core;
using Ericsson.Core.Models.ViewModels.Links;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.WebApi.Models.Kaltura;
using Newtonsoft.Json;

namespace Ericsson.Core.Models.ViewModels.Pages
{
    public class ProductPageModel : PageViewModel<ProductPage>
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public List<ProductPageModel> ParentProducts { get; set; }

        public List<ProductPageModel> SubProducts { get; set; }
        
        public List<Benefit> Benefits { get; set; }

        public XhtmlString Description { get; set; }

        public List<Highlight> Highlights { get; set; }

        public string Image { get; set; }
        
        public string HighlightImage { get; set; }

        public Tabs Tabs { get; set; }

        public List<EriDoc> Documents { get; set; }

        public string Thumbnail { get; set; }

        public LinkItemsModel ContentTags { get; set; }

        public KalturaMediaEntry KalturaMediaData { get; set; }

        public bool IsRAppProduct { get; set; }
        
        public Dictionary<string, List<string>> RAppFilters { get; set; }
        
        public ProductPageModel(ProductPage currentPage) : base(currentPage)
        {
            Tabs = currentPage.Tabs;
            Documents = currentPage.Documents?.ToList();

            ContentTags = new LinkItemsModel();

            if (currentPage.TryGetValidTagPage(out var tag))
            {
                ContentTags = new LinkItemsModel
                {
                    Heading = tag != null
                        ? !string.IsNullOrWhiteSpace(tag.Heading) ? tag.Heading : tag.Name
                        : string.Empty,
                    Items = ViewModelHelpers.ConvertToLinkItems(currentPage.ContentTags)
                };
            }

            if (!string.IsNullOrEmpty(currentPage.Image))
            {
                HighlightImage = Regex.Replace(currentPage.Image, "/main/", "/highlight/");
            }
            else
            {
                var fallbackImageRef = ServiceLocator.Current.GetInstance<ISettingRepository>()?.SiteSettings
                    ?.ListingImageFallback;
                if (!ContentReference.IsNullOrEmpty(fallbackImageRef))
                {
                    HighlightImage = fallbackImageRef!.GetFriendlyUrl();
                }
            }

            if (!string.IsNullOrEmpty(currentPage.KalturaMediaInformation))
            {
                KalturaMediaData =
                    JsonConvert.DeserializeObject<KalturaMediaEntry>(currentPage.KalturaMediaInformation);
            }

            IsRAppProduct = !string.IsNullOrEmpty(currentPage.Classification);
            RAppFilters = currentPage.RAppFilterCollection.ToRAppFilterDictionary();
        }
    }
}
