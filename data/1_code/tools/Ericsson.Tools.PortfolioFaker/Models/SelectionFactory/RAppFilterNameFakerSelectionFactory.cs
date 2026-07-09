using EPiServer;
using EPiServer.Core;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Tools.PortfolioFaker.Models.Pages;

namespace Ericsson.Tools.PortfolioFaker.Models.SelectionFactory;

public class RAppFilterNameFakerSelectionFactory(
    IContentRepository contentRepository) : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var list = new List<SelectItem>();

        var productPageContainer = contentRepository.GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault();
        
        if (productPageContainer is not { RAppFilters: not null } ||
            !productPageContainer.RAppFilters.Any()) return list;
        
        var rAppFiltersDictionary = productPageContainer.RAppFilters;

        list.AddRange(rAppFiltersDictionary.Select(s => new SelectItem
        {
            Text = s.FilterName,
            Value = s.FilterName
        }));

        return list;
    }
}