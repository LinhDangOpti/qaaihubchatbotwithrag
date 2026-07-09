using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Factories.Styles;

public abstract class BaseStyleFactory : ISelectionFactory
{
    public abstract Dictionary<string, string> SetupDropDown { get; }

    public virtual IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        foreach (var fadeIn in SetupDropDown)
        {
            yield return new SelectItem()
            {
                Text = fadeIn.Key,
                Value = fadeIn.Value
            };
        }
    }
}