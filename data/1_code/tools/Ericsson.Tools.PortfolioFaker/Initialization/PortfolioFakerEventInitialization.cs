using EPiServer;
using EPiServer.Core;
using EPiServer.DataAccess;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Tools.PortfolioFaker.Models.Pages;

namespace Ericsson.Tools.PortfolioFaker.Initialization;

[InitializableModule]
[ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
public class PortfolioFakerEventInitialization : IInitializableModule
{
    private static IContentRepository _contentRepository;
    
    
    public void Initialize(InitializationEngine context)
    {
        _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
        
        var events = ServiceLocator.Current.GetInstance<IContentEvents>();
        
        events.MovedContent += ContentEvents_MovedContent;
        events.PublishedContent += ContentEvents_PublishedContent;
    }

    private void ContentEvents_PublishedContent(object? sender, ContentEventArgs e)
    {
        //Foreach SubProducts, add or remove reference to ParentProducts of the referenced ProductPageFaker
        if (e.Content is ProductPageFaker currentProductPageFaker)
        {
            //find any references to currentProductPageFaker in ParentProducts of other ProductPageFaker and remove it if not in SubProducts
            var referenceInformationList = _contentRepository
                .GetReferencesToContent(currentProductPageFaker.ContentLink, false)
                .ToList();

            foreach (var referenceInformation in referenceInformationList)
            {
                var relatedPageWritableClone = _contentRepository.Get<ProductPageFaker>(referenceInformation.OwnerID)
                    .CreateWritableClone() as ProductPageFaker;

                if (relatedPageWritableClone.ParentProducts != null &&
                    relatedPageWritableClone.ParentProducts.Items.Any(i => i.ContentLink.ID == currentProductPageFaker.ContentLink.ID) &&
                    (currentProductPageFaker.SubProducts == null || 
                     !currentProductPageFaker.SubProducts.Items.Any() || 
                     !currentProductPageFaker.SubProducts.Items.Any(i => i.ContentLink.ID == relatedPageWritableClone.ContentLink.ID))
                    )
                {
                    var willBeRemovedParentPage = 
                        relatedPageWritableClone.ParentProducts.Items.FirstOrDefault(i =>
                            i.ContentLink.ID == currentProductPageFaker.ContentLink.ID);
                    
                    if (willBeRemovedParentPage != null)
                    {
                        relatedPageWritableClone.ParentProducts.Items.Remove(willBeRemovedParentPage);
                        _contentRepository.Save(relatedPageWritableClone, SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);
                    }
                }
            }
            
            //Add references in ParentProducts if it is in SubProducts but not in ParentProducts
            //Find ID that are in SubProducts but not in referenceInformationList
            if (currentProductPageFaker.SubProducts != null && currentProductPageFaker.SubProducts.Items.Any())
            {
                var subProductIds = currentProductPageFaker.SubProducts.Items.Select(i => i.ContentLink.ID).ToList();
                var referencedIds = referenceInformationList.Select(i => i.OwnerID.ID).ToList();
                var idsToAdd = subProductIds.Except(referencedIds).ToList();
                foreach (var idToAdd in idsToAdd)
                {
                    if (!_contentRepository.TryGet<ProductPageFaker>(new ContentReference(idToAdd), out var referencedProductPageFaker))
                        continue;
                
                    var referencedProductPageFakerWritableClone =
                        referencedProductPageFaker.CreateWritableClone() as ProductPageFaker;
                
                    if (referencedProductPageFakerWritableClone == null) continue;
                
                    //Check if the current ProductPageFaker is already in ParentProducts of the referenced ProductPageFaker
                    var isAlreadyInParentProducts = referencedProductPageFakerWritableClone.ParentProducts != null &&
                                                    referencedProductPageFakerWritableClone.ParentProducts.Items != null &&
                                                    referencedProductPageFakerWritableClone.ParentProducts.Items
                                                        .Any(i => i.ContentLink.ID == currentProductPageFaker.ContentLink.ID);
                
                    if (!isAlreadyInParentProducts)
                    {
                        if(referencedProductPageFakerWritableClone.ParentProducts == null)
                            referencedProductPageFakerWritableClone.ParentProducts = new ContentArea();
                    
                        referencedProductPageFakerWritableClone.ParentProducts.Items.Add(new ContentAreaItem
                            { ContentLink = currentProductPageFaker.ContentLink });
                    
                        _contentRepository.Save(referencedProductPageFakerWritableClone, SaveAction.ForceCurrentVersion,
                            AccessLevel.NoAccess);
                    }
                }
            }
        }
    }

    private void ContentEvents_MovedContent(object? sender, ContentEventArgs e)
    {
        //Remove all references of ProductPageFaker when it is deleted
        if (e.Content is ProductPageFaker currentRemovedPage && 
            e.TargetLink.ID == ContentReference.WasteBasket.ID)
        {
            var referenceInformationList = _contentRepository
                .GetReferencesToContent(currentRemovedPage.ContentLink, false)
                .ToList();

            if (!referenceInformationList.Any()) return;
            
            foreach (var referenceInformation in referenceInformationList)
            {
                var relatedPageWritableClone = _contentRepository.Get<ProductPageFaker>(referenceInformation.OwnerID)
                    .CreateWritableClone() as ProductPageFaker;

                if(relatedPageWritableClone == null) continue;
                
                //Find the reference in SubProducts and remove it
                if (relatedPageWritableClone.SubProducts != null && relatedPageWritableClone.SubProducts.Items != null)
                {
                    var willBeRemovedPage =
                        relatedPageWritableClone.SubProducts.Items.FirstOrDefault(i => i.ContentLink.ID == currentRemovedPage.ContentLink.ID);

                    if (willBeRemovedPage != null)
                    {
                        relatedPageWritableClone.SubProducts.Items.Remove(willBeRemovedPage);
                        _contentRepository.Save(relatedPageWritableClone, SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);
                    }
                }

                if (relatedPageWritableClone.ParentProducts != null && relatedPageWritableClone.ParentProducts.Items != null)
                {
                    //Find the reference in ParentProducts and remove it
                    var willBeRemovedParentPage =
                        relatedPageWritableClone.ParentProducts.Items.FirstOrDefault(i => i.ContentLink.ID == currentRemovedPage.ContentLink.ID);
                
                    if (willBeRemovedParentPage != null)
                    {
                        relatedPageWritableClone.ParentProducts.Items.Remove(willBeRemovedParentPage);
                        _contentRepository.Save(relatedPageWritableClone, SaveAction.ForceCurrentVersion, AccessLevel.NoAccess);
                    }
                }
            }
        }
    }

    public void Uninitialize(InitializationEngine context)
    {
        var events = ServiceLocator.Current.GetInstance<IContentEvents>();
        
        events.MovingContent -= ContentEvents_MovedContent;
        events.PublishedContent -= ContentEvents_PublishedContent;
    }
}