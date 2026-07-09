using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Factories;

public class HubHeroThemeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        yield return new SelectItem {Value = string.Empty, Text = "Dark"};
        yield return new SelectItem {Value = "light", Text = "Light"};
    }
}