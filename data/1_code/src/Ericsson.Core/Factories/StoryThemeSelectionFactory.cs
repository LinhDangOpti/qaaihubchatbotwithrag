using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Factories;

public class StoryThemeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        yield return new SelectItem { Value = Global.StoryTheme.Dark, Text = "Dark" };
        yield return new SelectItem { Value = Global.StoryTheme.Light, Text = "Light" };
    }
}