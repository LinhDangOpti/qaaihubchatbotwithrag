using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Factories;

public class HeroThemeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        yield return new SelectItem() { Value = Global.HeroTheme.Dark, Text = "Dark" };
        yield return new SelectItem() { Value = Global.HeroTheme.Light, Text = "Light" };
    }
}