using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
namespace Ericsson.Core.Factories
{
    public class MatchTypeSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            yield return new SelectItem { Text = "All", Value = Global.SearchMatch.All };
            yield return new SelectItem { Text = "Any", Value = Global.SearchMatch.Any };  
            yield return new SelectItem { Text = "Exact", Value = Global.SearchMatch.Exact };  
        }
    }
}