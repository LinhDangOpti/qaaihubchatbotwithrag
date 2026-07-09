using System.Collections.Generic;
using System.Linq;
using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.Models.Properties.ETR;

/// <summary>
/// Color theme drop down selector for ETR pages
/// </summary>
public class EtrThemeSelectionFactory : ISelectionFactory
{
    public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
    {
        var color = new List<SelectItem>
        {
            new() {Value = "blue", Text = "Blue"},
            new() {Value = "green4", Text = "Green"},
            new() {Value = "purple4", Text = "Purple"},
            new() {Value = "yellow", Text = "Yellow"},
            new() {Value = "orange4", Text = "Orange"},
            new() {Value = "red4", Text = "Red"},
        };

        return color.OrderBy(i => i.Text).ToList();
    }
}