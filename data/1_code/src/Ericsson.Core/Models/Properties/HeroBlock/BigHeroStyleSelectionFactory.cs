using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.HeroBlock;

public class BigHeroStyleSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        return new List<SelectItem>
        {
            new() {Value = "", Text = Global.HeroStyleConstants.Normal},
            new() {Value = Global.HeroStyleConstants.Centered, Text = Global.HeroStyleConstants.Centered},
        };
    }
}