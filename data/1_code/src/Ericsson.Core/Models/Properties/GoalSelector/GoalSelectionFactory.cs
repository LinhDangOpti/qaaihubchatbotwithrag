using System.Collections.Generic;
using System.Linq;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.GoalSelector
{
    public class GoalSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return Global.Goal.Dictionary.Select(i => new SelectItem
            {
                Value = i.Key,
                Text = i.Value
            });
        }
    }
}