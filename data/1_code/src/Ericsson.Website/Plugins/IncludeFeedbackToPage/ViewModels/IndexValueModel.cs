using System.Globalization;
using Ericsson.Core.Models.Pages.Abstractions;
namespace Ericsson.Website.Plugins.IncludeFeedbackToPage.ViewModels
{
    public class IndexValueModel
    {
        public string RootId { get; set; }
        public bool IsIncluded { get; set; }
    }
    public class ErrorPage
    {
        public SitePageData Page { get; set; }
        public string Exception { get; set; }
    }
    public class LanguagePage
    {
        public string Id { get; set; }
        public CultureInfo Culture { get; set; }
    }
}