using EPiServer;
using EPiServer.Core;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Tools.PortfolioFaker.Models.Pages;

namespace Ericsson.Tools.PortfolioFaker.Models.SelectionFactory;

public class RAppFilterValueFakerSelectionFactory(IContentRepository contentRepository) : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var list = new List<SelectItem>();

        var productPageContainer = contentRepository.GetChildren<ProductPageContainerFaker>(ContentReference.StartPage)
            .FirstOrDefault();
        
        if (productPageContainer is not { RAppFilters: not null } ||
            !productPageContainer.RAppFilters.Any()) return list;
        
        var rAppFiltersDictionary = productPageContainer.RAppFilters;

        foreach (var filter in rAppFiltersDictionary)
        {
            foreach (var value in filter.Values)
            {
                list.Add(new SelectItem
                {
                    Text = $"{filter.FilterName} - {value}",
                    Value = value
                });
            }
        }

        return list;
    }
}