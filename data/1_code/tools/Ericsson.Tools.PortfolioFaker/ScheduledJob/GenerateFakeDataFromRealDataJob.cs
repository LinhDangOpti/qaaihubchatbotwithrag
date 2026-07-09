using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Schedulers.ProductCatalog.Interfaces;
using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Ericsson.Tools.PortfolioFaker.Models.Blocks;
using Ericsson.Tools.PortfolioFaker.Models.Pages;
using ProductPageComponents=Ericsson.Core.Models.Pages.ProductPageComponents;

namespace Ericsson.Tools.PortfolioFaker.ScheduledJob;

[ScheduledPlugIn(DisplayName = "Generate Fake Data From Real Data Job",
    Description = "Generates fake data based on existing real data in the system.",
    SortIndex = 1)]
public class GenerateFakeDataFromRealDataJob : ScheduledJobBase
{
    public static string FakeDataContainerName => "Fake Portfolio";
    
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly IContentRepository _contentRepository;
    private readonly IProductReaderHelper _productReaderHelper;

    private ProductPageContainerFaker? _productPageContainerFaker;
    private List<Product> _structureProducts;
        
    public GenerateFakeDataFromRealDataJob(
        IContentRepository contentRepository, 
        IProductReaderHelper productReaderHelper)
    {
        _cancellationTokenSource = new CancellationTokenSource();
        
        _contentRepository = contentRepository;
        _productReaderHelper = productReaderHelper;
    }

    public void test()
    {
        //Get fake data container
        _productPageContainerFaker = _contentRepository
            .GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault(i => i.Name == FakeDataContainerName);

        var productPageContainerFakerWritableClone = _productPageContainerFaker.CreateWritableClone() as ProductPageContainerFaker;
        
        var readyForTrial = productPageContainerFakerWritableClone.RAppFilters.FirstOrDefault(i => i.FilterName == "Ready for Trial");
        
        readyForTrial.Values.Add("No");
        
        _contentRepository.Save(productPageContainerFakerWritableClone, SaveAction.ForceCurrentVersion | SaveAction.Patch, AccessLevel.NoAccess);
    }
    
    public override string Execute()
    {
        try
        {
            var userImpersonation = ServiceLocator.Current.GetInstance<IUserImpersonation>();
            var servicePrincipal = userImpersonation.CreatePrincipal("Service Account");
            Thread.CurrentPrincipal = servicePrincipal;

            //Get fake data container
            _productPageContainerFaker = GetRootFakeDataContainer();

            if (_productPageContainerFaker == null)
            {
                return "No fake data container found.";
            }

            // Clear existing RApp filters in container dictionary
            var productPageContainerFakerWritableClone = _productPageContainerFaker.CreateWritableClone() as ProductPageContainerFaker;
            productPageContainerFakerWritableClone.RAppFilters = new List<RAppFilterDictionaryBlockFaker>();
            _contentRepository.Save(productPageContainerFakerWritableClone, SaveAction.ForceCurrentVersion | SaveAction.Patch, AccessLevel.NoAccess);
            
            var productPageFakers = _contentRepository.GetChildren<ProductPageFaker>(_productPageContainerFaker.ContentLink);
            
            if(productPageFakers != null && productPageFakers.Any())
            {
                foreach (var pageFaker in productPageFakers)
                {
                    _contentRepository.Delete(pageFaker.ContentLink, true, AccessLevel.NoAccess);
                }
            }
            
            var productStructureResponse = _productReaderHelper.ReadProductStructure().Result;

            _structureProducts = productStructureResponse?.Products.ToList() ?? [];
            
            if (_structureProducts.Count <= 0)
            {
                return "Product Structure is empty";
            }
            
            var noParentProductsInStructure = _structureProducts.Where(x => !x.ParentProducts.Any()).ToList();
            
            var insertedProductPageFakers = new List<ContentReference>();
            
            foreach (var product in noParentProductsInStructure)
            {
                var newInsertedProductPageFaker = ImportProductPageFaker(product, _productPageContainerFaker.ContentLink);
                
                if (product.SubProducts != null && product.SubProducts.Any())
                {
                    TraverseChildPages(product, newInsertedProductPageFaker);
                }
            }
            
            // Add ParentProducts to each ProductPageFaker
            productPageFakers = _contentRepository.GetChildren<ProductPageFaker>(_productPageContainerFaker.ContentLink);
            
            foreach (var pageFaker in productPageFakers)
            {
                AddParentToParentProductProperty(pageFaker);
            }
            
        }
        catch (Exception e)
        {
            return e.Message;
        }
        
        return "Job completed successfully.";
    }

    private void TraverseChildPages(Product product, ContentReference parentPage)
    {
        product.SubProducts?.ForEach(subProduct =>
        {
            var productFromStructure = _structureProducts.FirstOrDefault(i => i.Code.Equals(subProduct.Code));
            
            var newInsertedProductPageFaker = ImportProductPageFaker(productFromStructure, parentPage);
            
            if (!ContentReference.IsNullOrEmpty(newInsertedProductPageFaker) && 
                productFromStructure.SubProducts != null && 
                productFromStructure.SubProducts.Any())
            {
                TraverseChildPages(productFromStructure, newInsertedProductPageFaker);
            }
        });
    }
    
    private ContentReference ImportProductPageFaker(Product product, ContentReference parentPage)
    {
        try
        {
            var currentCode = product.Code;
            var productResponse = _productReaderHelper.ReadProductDetails(product.Code).Result;
            
            var existingFakeProductPage = _contentRepository
                .GetChildren<ProductPageFaker>(_productPageContainerFaker.ContentLink)
                .FirstOrDefault(x => x.Code == product.Code);

            // Add existing page to SubProducts property of parent
            if (existingFakeProductPage != null)
            {
                AddProductPageToParentSubProducts(existingFakeProductPage.ContentLink, parentPage);
            
                return existingFakeProductPage.ContentLink;
            }
            
            if(productResponse?.Product == null)
            {
                return ContentReference.EmptyReference;
            }

            // Create new ProductPageFaker
            product = productResponse.Product;
            product.Code = currentCode;
            
            var newProductPageFaker = _contentRepository.GetDefault<ProductPageFaker>(_productPageContainerFaker.ContentLink);
        
            newProductPageFaker.ContentGuid = Guid.NewGuid();

            newProductPageFaker.ContentOwnerEmail = "service_acocunt@ericsson.com";
            newProductPageFaker.Preamble = product.Preamble;
            newProductPageFaker.MetaDescription = product.MetaDescription;
            newProductPageFaker.Description = new XhtmlString(product.Description);
            newProductPageFaker.Heading = product.Heading;
            newProductPageFaker.PageName = product.Name ?? product.Heading;
            newProductPageFaker.Code = product.Code;
            newProductPageFaker.Keywords = product.Keywords;
            newProductPageFaker.CategoryTags = product.CategoryTags;
            newProductPageFaker.Image = product.Image;
            newProductPageFaker.ImageAltText = product.ImageAltText;
            newProductPageFaker.Thumbnail = product.Thumbnail;
            newProductPageFaker.ThumbnailAltText = product.ThumbnailAltText;
            newProductPageFaker.Classification = product.Classification;
            
            var savedProductPageFaker = _contentRepository.Save(newProductPageFaker, SaveAction.Publish, AccessLevel.NoAccess);

            var savedProductPageFakerClone = (ProductPageFaker) _contentRepository.Get<ProductPageFaker>(savedProductPageFaker).CreateWritableClone();
            
            //create BenefitBlockFaker if exist and add to Benefits property
            savedProductPageFakerClone.Benefits = ConvertToBenefitBlocks(product.Benefits, savedProductPageFaker).ToList();
            savedProductPageFakerClone.CustomTabs = ConvertToCustomTabBlocks(product.CustomTabs, savedProductPageFaker).ToList();
            savedProductPageFakerClone.Highlights = ConvertToHighlightBlocks(product.Highlights, savedProductPageFaker).ToList();
            savedProductPageFakerClone.Eridocs = ConvertToEridocBlocks(product.Documents, savedProductPageFaker).ToList();
            savedProductPageFakerClone.Links = ConvertToLinkBlocks(product.Links, savedProductPageFaker).ToList();
            savedProductPageFakerClone.ErkPlays = ConvertToErkPlayBlocks(product.ErkPlay, savedProductPageFaker).ToList();

            // Add rApp filters to Dictionary property in Product page container if not exist and save it
            AddRAppFiltersToContainerDictionary(product.Classification);
            
            // Add rApp filter selection blocks to ProductPageFaker if classification exist
            savedProductPageFakerClone.RAppFilters = ConvertToRAppFilterSelectionBlocks(product.Classification, savedProductPageFaker)?.ToList();
            
            _contentRepository.Save(savedProductPageFakerClone, SaveAction.ForceCurrentVersion | SaveAction.Patch, AccessLevel.NoAccess);
            
            // Add new page to SubProducts property of parent
            AddProductPageToParentSubProducts(savedProductPageFaker, parentPage);
            
            return savedProductPageFaker;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        return ContentReference.EmptyReference;
    }
    
    private IList<BenefitBlockFaker> ConvertToBenefitBlocks(List<Benefit> benefits, ContentReference currentProductPageFaker)
    {
        var benefitBlocks = new List<BenefitBlockFaker>();

        if (benefits == null || benefits.Count == 0)
            return benefitBlocks;
        
        foreach (var benefit in benefits)
        {
            var benefitBlock = _contentRepository.GetDefault<BenefitBlockFaker>(currentProductPageFaker);
            benefitBlock.Title = benefit.Title;
            benefitBlock.Description = benefit.Description;
            benefitBlock.SortOrder = benefit.SortOrder;
            
            var newIContent = (IContent)benefitBlock;
            newIContent.Name = benefit.Title;
            
            benefitBlocks.Add(benefitBlock);
        }

        return benefitBlocks;
    }
    
    private IList<CustomTabFaker> ConvertToCustomTabBlocks(List<CustomTab> customTabs, ContentReference currentProductPageFaker)
    {
        var customTabBlocks = new List<CustomTabFaker>();
        
        if(customTabs == null || customTabs.Count == 0)
            return customTabBlocks;
        
        foreach (var customTab in customTabs)
        {
            var customTabBlock = _contentRepository.GetDefault<CustomTabFaker>(currentProductPageFaker);
            customTabBlock.Name = customTab.Name;
            customTabBlock.Content = new XhtmlString(customTab.Content);
            customTabBlock.SortOrder = customTab.SortOrder;
            
            var newIContent = (IContent)customTabBlock;
            newIContent.Name = customTab.Name;
            
            customTabBlocks.Add(customTabBlock);
        }
        
        return customTabBlocks;
    }
    
    private IList<HighlightBlockFaker> ConvertToHighlightBlocks(List<Highlight> highlights, ContentReference currentProductPageFaker)
    {
        var highlightBlocks = new List<HighlightBlockFaker>();

        if (highlights == null || !highlights.Any())
            return highlightBlocks;
        
        foreach (var highlight in highlights)
        {
            var highlightBlock = _contentRepository.GetDefault<HighlightBlockFaker>(currentProductPageFaker);
            highlightBlock.Header = highlight.Header;
            highlightBlock.Image = highlight.Image;
            highlightBlock.PreambleText = highlight.PreambleText;
            highlightBlock.Url = highlight.Url;
            highlightBlock.UrlText = highlight.UrlText;
            highlightBlock.Types = highlight.HighlightTypes != null ? highlight.HighlightTypes.Select(i => i.Type).ToList() : [];
            
            var newIContent = (IContent)highlightBlock;
            newIContent.Name = highlight.Header;
            
            highlightBlocks.Add(highlightBlock);
        }
        
        return highlightBlocks;
    }
    
    private IList<EridocBlockFaker> ConvertToEridocBlocks(List<EriDoc> eridocs, ContentReference currentProductPageFaker)
    {
        var eridocBlocks = new List<EridocBlockFaker>();

        if (eridocs == null || eridocs.Count == 0)
            return eridocBlocks;
        
        foreach (var eridoc in eridocs)
        {
            var eridocBlock = _contentRepository.GetDefault<EridocBlockFaker>(currentProductPageFaker);
            eridocBlock.DocumentNumber = eridoc.DocumentNumber;
            eridocBlock.Description = eridoc.Description;
            eridocBlock.DocumentType = eridoc.DocumentType;
            eridocBlock.Format = eridoc.Format;
            eridocBlock.ObjectId = eridoc.ObjectId;
            eridocBlock.Revision = eridoc.Revision;
            eridocBlock.Size = (int)eridoc.Size;
            
            var newIContent = (IContent)eridocBlock;
            newIContent.Name = $"Eridoc - {eridoc.DocumentNumber}";
            
            eridocBlocks.Add(eridocBlock);
        }

        return eridocBlocks;
    }
    
    private IList<LinkBlockFaker> ConvertToLinkBlocks(List<Link> links, ContentReference currentProductPageFaker)
    {
        var linkBlocks = new List<LinkBlockFaker>();
        
        if(links == null || links.Count == 0)
            return linkBlocks;
        
        foreach (var link in links)
        {
            var linkBlock = _contentRepository.GetDefault<LinkBlockFaker>(currentProductPageFaker);
            linkBlock.Url = link.Url;
            linkBlock.UrlText = link.UrlText;
            
            var newIContent = (IContent)linkBlock;
            newIContent.Name = $"Link - {link.UrlText}";
            
            linkBlocks.Add(linkBlock);
        }
        
        return linkBlocks;
    }
    
    private IList<ErkPlayBlockFaker> ConvertToErkPlayBlocks(ErkPlayId erkPlay, ContentReference currentProductPageFaker)
    {
        var erkPlayBlocks = new List<ErkPlayBlockFaker>();
        
        if(erkPlay == null)
            return erkPlayBlocks;
        
        var erkPlayBlock = _contentRepository.GetDefault<ErkPlayBlockFaker>(currentProductPageFaker);
        erkPlayBlock.Code = erkPlay.Code;
        erkPlayBlock.KalturaId = erkPlay.KalturaId;
        erkPlayBlock.ObjectId = erkPlay.ObjectId;
        erkPlayBlock.ThumbUrl = erkPlay.ThumbUrl;
        
        var newIContent = (IContent)erkPlayBlock;
        newIContent.Name = $"ErkPlay - {erkPlay.Code}";
        
        erkPlayBlocks.Add(erkPlayBlock);
        
        return erkPlayBlocks;
    }
    
    private IList<RAppFilterSelectionBlockFaker> ConvertToRAppFilterSelectionBlocks(string classification, ContentReference currentProductPageFaker)
    {
        var keyValuePairList = ConvertClassificationToRAppFilterKeyValuePairList(classification);

        if (!keyValuePairList.Any())
            return null;
        
        var rAppFilterSelectionBlocks = new List<RAppFilterSelectionBlockFaker>();
        
        foreach (var keyValuePair in keyValuePairList)
        {
            foreach (var filterValue in keyValuePair.Value)
            {
                if(string.IsNullOrEmpty(filterValue))
                    continue;
                
                var rAppFilterSelectionBlockFaker = _contentRepository.GetDefault<RAppFilterSelectionBlockFaker>(currentProductPageFaker);
                rAppFilterSelectionBlockFaker.FilterName = keyValuePair.Key;
                rAppFilterSelectionBlockFaker.Value = filterValue;
            
                var newIContent = (IContent)rAppFilterSelectionBlockFaker;
                newIContent.Name = $"rApp-{keyValuePair.Key}-{filterValue}";
                
                rAppFilterSelectionBlocks.Add(rAppFilterSelectionBlockFaker);
            }
        }
        
        return rAppFilterSelectionBlocks;
    }

    private void AddRAppFiltersToContainerDictionary(string classification)
    {
        if(string.IsNullOrEmpty(classification))
            return;
        
        try
        {
            var keyValuePairList = ConvertClassificationToRAppFilterKeyValuePairList(classification);

            var productPageContainerFakerWritableClone = GetRootFakeDataContainer()?.CreateWritableClone() as ProductPageContainerFaker;
            
            productPageContainerFakerWritableClone.RAppFilters ??= new List<RAppFilterDictionaryBlockFaker>();

            var upsertedFilters =productPageContainerFakerWritableClone.RAppFilters;
            
            foreach (var keyValuePair in keyValuePairList)
            {
                var existingRAppFilterBlock = productPageContainerFakerWritableClone.RAppFilters.FirstOrDefault(i =>
                    i.FilterName.Equals(keyValuePair.Key, StringComparison.OrdinalIgnoreCase));
                    
                if (existingRAppFilterBlock == null)
                {
                    var rAppFilterDictionaryBlockFaker = _contentRepository.GetDefault<RAppFilterDictionaryBlockFaker>(productPageContainerFakerWritableClone.ContentLink);
                    rAppFilterDictionaryBlockFaker.FilterName = keyValuePair.Key;
                    rAppFilterDictionaryBlockFaker.Values = keyValuePair.Value;
                    
                    var newIContent = (IContent)rAppFilterDictionaryBlockFaker;
                    newIContent.Name = $"rApp - {keyValuePair.Key}";
                
                    upsertedFilters.Add(rAppFilterDictionaryBlockFaker);
                }
                else
                {
                    // Compare existing values with new values and only add missing values to avoid duplicates
                    var existingValues = existingRAppFilterBlock.Values ?? [];
                    var newValues = keyValuePair.Value ?? [];
                    var valuesToAdd = newValues.Where(v => !existingValues.Contains(v)).ToList();
                    
                    if (valuesToAdd.Any())
                    {
                        existingRAppFilterBlock.Values.AddRange(valuesToAdd);
                    }
                }
                
                _contentRepository.Save(productPageContainerFakerWritableClone, SaveAction.ForceCurrentVersion | SaveAction.Patch, AccessLevel.NoAccess);
            }
        }
        catch (Exception e)
        {
            
        }
    }
    
    private void AddProductPageToParentSubProducts(ContentReference currentProductPageFaker, ContentReference parentPage)
    {
        if (!_contentRepository.TryGet(parentPage, out ProductPageFaker productParentPage)) return;
        
        if (productParentPage != null && (productParentPage.SubProducts == null || productParentPage.SubProducts.IsEmpty ||
                                          productParentPage.SubProducts.Items.All(i => i.ContentLink != currentProductPageFaker)))
        {
            var productParentPageWritable = productParentPage.CreateWritableClone() as ProductPageFaker;
                
            if(productParentPageWritable.SubProducts == null)
                productParentPageWritable.SubProducts = new ContentArea();
            
            productParentPageWritable.SubProducts.Items.Add(new ContentAreaItem
            {
                ContentLink = currentProductPageFaker
            });
                
            _contentRepository.Save(productParentPageWritable, SaveAction.ForceCurrentVersion | SaveAction.Patch, AccessLevel.NoAccess);
        }
    }

    private void AddParentToParentProductProperty(ProductPageFaker currentProductPageFaker)
    {
        if(currentProductPageFaker.SubProducts == null || currentProductPageFaker.SubProducts.IsEmpty) return;
        
        foreach (var subProduct in currentProductPageFaker.SubProducts.Items)
        {
            if (!_contentRepository.TryGet(subProduct.ContentLink, out ProductPageFaker subProductPage)) continue;
            
            var subProductWritable = subProductPage.CreateWritableClone() as ProductPageFaker;
            
            if(subProductWritable == null) continue;
            
            if(subProductWritable.ParentProducts == null)
                subProductWritable.ParentProducts = new ContentArea();
            
            if(subProductWritable.ParentProducts.Items.All(i => i.ContentLink != currentProductPageFaker.ContentLink))
            {
                subProductWritable.ParentProducts.Items.Add(new ContentAreaItem
                {
                    ContentLink = currentProductPageFaker.ContentLink
                });
                
                _contentRepository.Save(subProductWritable, SaveAction.ForceCurrentVersion | SaveAction.Patch, AccessLevel.NoAccess);
            }
        }
    }
    
    private List<KeyValuePair<string, List<string>>> ConvertClassificationToRAppFilterKeyValuePairList(string classification)
    {
        if(string.IsNullOrEmpty(classification))
            return [];
        
        var keyValuePairList = new List<KeyValuePair<string, List<string>>>();
        
        try
        {
            var rApp = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductPageComponents.RApp>(classification);
            
            if (rApp == null || rApp.IsNullOrEmpty()) 
                return keyValuePairList;
            
            foreach (var rAppRAppFilter in rApp.RAppFilters)
            {
                var validFilterValues = rAppRAppFilter.Value?.Where(i => !string.IsNullOrEmpty(i)).ToList() ?? [];
                    
                if (validFilterValues.Any())
                {
                    keyValuePairList.Add(new KeyValuePair<string, List<string>>(rAppRAppFilter.Key, validFilterValues));
                }
            }
        }
        catch (Exception e)
        {
            
        }

        return keyValuePairList;
    }
    
    private ProductPageContainerFaker? GetRootFakeDataContainer()
    {
        return _contentRepository.GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault(i => i.Name == FakeDataContainerName);
    }
}