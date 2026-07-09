using System.Globalization;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Website.Plugins.SearchAssetPane.ViewModels
{
    public class IndexValueModel
    {
        public string Query { get; set; }
        public string RootId { get; set; }
    }

    public class ErrorPage
    {
        public PublicContentPage Page { get; set; }
        public string Exception { get; set; }
    }

    public class LanguagePage
    {
        public string Id { get; set; }
        public CultureInfo Culture { get; set; }
    }
}