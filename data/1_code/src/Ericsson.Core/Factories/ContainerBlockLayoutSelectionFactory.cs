using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Define width option in container block
    /// </summary>
    public class ContainerBlockLayoutSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem { Value = ContainerBlockLayoutValue.One_Two, Text = "33% + 66%" },
                new SelectItem { Value = ContainerBlockLayoutValue.One_One, Text = "50% + 50%" },
                new SelectItem { Value = ContainerBlockLayoutValue.Two_One, Text = "66% + 33%" },
            };
        }
    }

    public static class ContainerBlockLayoutValue
    {
        public const string One_Two = "33-66";
        public const string One_One = "50-50";
        public const string Two_One = "66-33";
    }

    public static class ContainerBlockColumnWidth
    {
        public const string OneThirdWidth = "one-third-width";
        public const string HalfWidth = "half-width";
        public const string TwoThirdWidth = "two-third-width";
    }
}