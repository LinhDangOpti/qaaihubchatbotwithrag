namespace Ericsson.Core.Models.ViewModels.Links
{
    /// <summary>
    /// Individual model for each list item (link in some listing block like List Editorial).
    /// </summary>
    public class ListItemModel
    {
        public string LinkTitle { get; set; }

        public string LinkText { get; set; }

        public string LinkUrl { get; set; }

        public string LinkTarget { get; set; }

        public bool IsFile { get; set; }

        public string LinkFileExtension { get; set; }

    }
}