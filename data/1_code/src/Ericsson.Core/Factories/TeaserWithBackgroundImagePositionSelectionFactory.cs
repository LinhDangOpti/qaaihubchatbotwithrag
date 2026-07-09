using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Factories;

public class TeaserWithBackgroundImagePositionSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        yield return new SelectItem { Value = "left", Text = "Left" };
        yield return new SelectItem { Value = "right", Text = "Right" };
    }
}