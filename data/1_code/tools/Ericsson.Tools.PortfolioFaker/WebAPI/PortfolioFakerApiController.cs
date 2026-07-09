using EPiServer;
using EPiServer.Core;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Tools.PortfolioFaker.Models.API;
using Ericsson.Tools.PortfolioFaker.Models.Blocks;
using Ericsson.Tools.PortfolioFaker.Models.Pages;
using Ericsson.Tools.PortfolioFaker.ScheduledJob;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Ericsson.Tools.PortfolioFaker.WebAPI;

[Route("api/portfolio-faker/[action]")]
public class PortfolioFakerApiController : ControllerBase
{
    private readonly IContentRepository _contentRepository;
    private readonly IWebsiteCache _websiteCache;
    
    private static string IsoDateFormat => "yyyy-MM-ddTHH:mm:ssZ";

    public PortfolioFakerApiController(
        IContentRepository contentRepository, 
        ICachingProviderFactory cachingProviderFactory)
    {
        _contentRepository = contentRepository;
        _websiteCache = cachingProviderFactory.Create();
    }

    [HttpGet]
    public IActionResult Categories()
    {
        var cacheKey = "PortfolioFakerApi_Categories";

        var result = new CategoriesFakerApiModel
        {
            Categories = []
        };
        
        var fakeDataContainer = _contentRepository.GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault(i => i.Name == GenerateFakeDataFromRealDataJob.FakeDataContainerName);
        
        if (fakeDataContainer == null)
        {
            return Ok(result);
        }
        
        if (!string.IsNullOrEmpty(fakeDataContainer.ProductStructureApiResponseCode))
        {
            return StatusCode(int.Parse(fakeDataContainer.ProductStructureApiResponseCode), "Simulated response code from fake data.");
        }
        
        if (_websiteCache.TryGet(cacheKey, out CategoriesFakerApiModel cachedResult))
        {
            return Ok(cachedResult);
        }
        
        var productPageFakers = _contentRepository.GetChildren<ProductPageFaker>(fakeDataContainer.ContentLink);

        foreach (var pageFaker in productPageFakers)
        {
            result.Categories.Add(ConvertProductPageFakerToCategoryModel(pageFaker));
        }
        
        _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
        
        return Ok(result);
    }
    
    [HttpGet]
    public IActionResult Category([FromQuery] string code)
    {
        if(string.IsNullOrEmpty(code))
        {
            return BadRequest("Code is required.");
        }
        
        var fakeDataContainer = _contentRepository.GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault(i => i.Name == GenerateFakeDataFromRealDataJob.FakeDataContainerName);
        
        if (fakeDataContainer == null)
        {
            return BadRequest("Fake data container not found.");
        }
        
        var cacheKey = $"PortfolioFakerApi_Category_{code}";
        
        if (_websiteCache.TryGet(cacheKey, out CategoryDetailFakerApiModel cachedResult))
        {
            return Ok(cachedResult);
        }
        
        var matchedProductPageFaker = _contentRepository
            .GetChildren<ProductPageFaker>(fakeDataContainer.ContentLink)
            .FirstOrDefault(i => i.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

        if (matchedProductPageFaker == null)
        {
            return BadRequest("Category not found.");
        }

        //Return fake status code if not empty
        if (!string.IsNullOrEmpty(matchedProductPageFaker.ApiResponseCode))
        {
            return StatusCode(int.Parse(matchedProductPageFaker.ApiResponseCode), "Simulated response code from fake data.");
        }
        
        var result = new CategoryDetailFakerApiModel
        {
            CreationTime = matchedProductPageFaker.Created.ToUniversalTime().ToString(IsoDateFormat),
            Description = matchedProductPageFaker.Description != null ? matchedProductPageFaker.Description.ToString() : null,
            Heading = matchedProductPageFaker.Heading,
            Image = matchedProductPageFaker.Image,
            ImageAltText = matchedProductPageFaker.ImageAltText,
            MetaRobots = matchedProductPageFaker.SearchEngineVisibility,
            ModifiedTime = matchedProductPageFaker.Changed.ToUniversalTime().ToString(IsoDateFormat),
            PageTitle = matchedProductPageFaker.Name,
            Preamble = matchedProductPageFaker.Preamble,
            Thumbnail = matchedProductPageFaker.Thumbnail,
            ThumbnailAltText = matchedProductPageFaker.ThumbnailAltText,

            Classification = CreateJsonStringForRAppFilter(matchedProductPageFaker),
            
            CategoryTags = matchedProductPageFaker.CategoryTags != null ? matchedProductPageFaker.CategoryTags.ToList() : [],
            Keywords = matchedProductPageFaker.Keywords != null ? matchedProductPageFaker.Keywords.ToList() : [],
            Benefits = ConvertBenefitsToApiModel(matchedProductPageFaker.Benefits),
            CustomTabs = ConvertCustomTabsToApiModel(matchedProductPageFaker.CustomTabs),
            Highlights = ConvertHighlightsToApiModel(matchedProductPageFaker.Highlights),
            Eridocs = ConvertEridocsToApiModel(matchedProductPageFaker.Eridocs),
            Links = ConvertLinksToApiModel(matchedProductPageFaker.Links),
            ErkPlayId = ConvertErkPlaysToApiModel(matchedProductPageFaker.ErkPlays)
        };
        
        _websiteCache.Insert(cacheKey, result, _websiteCache.GetCacheEvictionPolicy());
        
        return Ok(result);
    }

    #region Private methods

    private CategoryFakerApiModel ConvertProductPageFakerToCategoryModel(ProductPageFaker pageFaker)
    {
        var model = new CategoryFakerApiModel
        {
            Code = pageFaker.Code,
            CreatedTime = pageFaker.Created.ToUniversalTime().ToString(IsoDateFormat),
            ModifidedTime = pageFaker.Changed.ToUniversalTime().ToString(IsoDateFormat),
            Name = pageFaker.Heading,
            ParentCategories = [],
            SubCategories = []
        };

        //Get parent categories
        if (pageFaker.ParentProducts is {IsEmpty: false})
        {
            foreach (var item in pageFaker.ParentProducts.Items)
            {
                var subProductPageFaker = _contentRepository.Get<ProductPageFaker>(item.ContentLink);

                model.ParentCategories.Add(new RelatedCategoryFakerApiModel
                {
                    Code = subProductPageFaker.Code,
                    Name = subProductPageFaker.Heading
                });
            }
        }
        
        //Get sub categories
        if(pageFaker.SubProducts is { IsEmpty: false })
        {
            foreach (var item in pageFaker.SubProducts.Items)
            {
                var subProductPageFaker = _contentRepository.Get<ProductPageFaker>(item.ContentLink);

                model.SubCategories.Add(new RelatedCategoryFakerApiModel
                {
                    Code = subProductPageFaker.Code,
                    Name = subProductPageFaker.Heading
                });
            }
        }
        
        return model;
    }
    
    private CategoryDetailErkPlayIdFakerApiModel ConvertErkPlaysToApiModel(IList<ErkPlayBlockFaker>? erkPlays)
    {
        if(erkPlays == null || !erkPlays.Any())
        {
            return null;
        }

        var firstOrDefault = erkPlays.FirstOrDefault(); 
        
        var result = new CategoryDetailErkPlayIdFakerApiModel
        {
            Code = firstOrDefault.Code,
            ObjectId = firstOrDefault.ObjectId,
            KalturaId = firstOrDefault.KalturaId,
            ThumbUrl = firstOrDefault.ThumbUrl,
        };
        
        return result;
    }

    private List<CategoryDetailLinkFakerApiModel> ConvertLinksToApiModel(IList<LinkBlockFaker>? links)
    {
        var list = new List<CategoryDetailLinkFakerApiModel>();
        
        if(links == null || !links.Any())
        {
            return list;
        }

        foreach (var link in links)
        {
            list.Add(new CategoryDetailLinkFakerApiModel
            {
                Url = link.Url,
                UrlText = link.UrlText,
            });
        }

        return list;
    }

    private List<CategoryDetailDocumentFakerApiModel> ConvertEridocsToApiModel(IList<EridocBlockFaker>? eridocs)
    {
        var list = new List<CategoryDetailDocumentFakerApiModel>();
        
        if(eridocs == null || !eridocs.Any())
        {
            return list;
        }

        foreach (var eridoc in eridocs)
        {
            list.Add(new CategoryDetailDocumentFakerApiModel
            {
                Description = eridoc.Description,
                DocumentNumber = eridoc.DocumentNumber,
                DocumentType = eridoc.DocumentType,
                Format = eridoc.Format,
                ObjectId = eridoc.ObjectId,
                Revision = eridoc.Revision,
                Size = eridoc.Size,
            });
        }

        return list;
    }

    private List<CategoryDetailHighlightFakerApiModel> ConvertHighlightsToApiModel(IList<HighlightBlockFaker>? highlights)
    {
        var list = new List<CategoryDetailHighlightFakerApiModel>();
        
        if(highlights == null || !highlights.Any())
        {
            return list;
        }

        foreach (var highlight in highlights)
        {
            list.Add(new CategoryDetailHighlightFakerApiModel
            {
                Header = highlight.Header,
                Image = highlight.Image,
                PreambleText = highlight.PreambleText,
                Url = highlight.Url,
                UrlText = highlight.UrlText,
                Types = highlight.Types,
            });
        }

        return list;
    }

    private List<CategoryDetailCustomTabFakerApiModel> ConvertCustomTabsToApiModel(IList<CustomTabFaker>? customTabs)
    {
        var list = new List<CategoryDetailCustomTabFakerApiModel>();
        
        if(customTabs == null || !customTabs.Any())
        {
            return list;
        }

        var index = 0;
        foreach (var tab in customTabs)
        {
            list.Add(new CategoryDetailCustomTabFakerApiModel
            {
                Content = tab.Content != null ? tab.Content.ToString() : null,
                Name = tab.Name,
                SortOrder = index
            });
            
            index++;
        }

        return list;
    }

    private List<CategoryDetailBenefitFakerApiModel> ConvertBenefitsToApiModel(IList<BenefitBlockFaker>? benefits)
    {
        var list = new List<CategoryDetailBenefitFakerApiModel>();
        
        if(benefits == null || !benefits.Any())
        {
            return list;
        }

        var index = 0;
        foreach (var benefit in benefits)
        {
            list.Add(new CategoryDetailBenefitFakerApiModel
            {
                Description = benefit.Description,
                Title = benefit.Title,
                SortOrder = index
            });
            
            index++;
        }

        return list;
    }

    private string CreateJsonStringForRAppFilter(ProductPageFaker productPageFaker)
    {
        if(productPageFaker == null || productPageFaker.RAppFilters == null || !productPageFaker.RAppFilters.Any())
        {
            return null;
        }

        var productPageContainerFaker = _contentRepository.GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault();

        var dictionary = new Dictionary<string, List<string>>();
        
        foreach (var filter in productPageContainerFaker.RAppFilters)
        {
            var rAppValueList = productPageFaker.RAppFilters
                .Where(i => i.FilterName.Equals(filter.FilterName))
                .Select(i => i.Value)
                .ToList();
            
            dictionary.Add(filter.FilterName, rAppValueList);
        }
        
        var rAppFilter = new Dictionary<string, object>
        {
            { "rAPP filters - MANUAL-RAPPS", dictionary }
        }; 
        
        var jsonString = JsonConvert.SerializeObject(rAppFilter);
        
        return jsonString;
    }

    #endregion
}