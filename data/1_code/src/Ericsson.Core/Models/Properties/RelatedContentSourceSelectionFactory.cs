using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business;

namespace Ericsson.Core.Models.Properties;

public class RelatedContentSourceSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return new List<SelectItem>
        {
            new() {Text = "Bright Edge", Value = RelatedContentSource.BrightEdge},
            new() {Text = "Word Cloud", Value = RelatedContentSource.WordCloud},
        };
    }
}