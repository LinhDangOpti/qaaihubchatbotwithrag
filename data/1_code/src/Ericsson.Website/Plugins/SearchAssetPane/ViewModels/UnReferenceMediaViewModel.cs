using System.Collections.Generic;

namespace Ericsson.Website.Plugins.SearchAssetPane.ViewModels
{
    public class UnReferenceMediaViewModel
    {
        public int Total { get; set; }

        public List<UnReferenceMediaData> Data { get; set; } = new();
    }

    public class UnReferenceMediaData
    {
        public int Id { get; set; }

        public string ContentLink { get; set; }

        public string Path { get; set; }

        public string EditUrl { get; set; }
    }
}