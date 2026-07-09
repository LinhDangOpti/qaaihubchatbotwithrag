using System.Globalization;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ericsson.Website.Plugins.ChangingIndexValue.ViewModels
{
    public class IndexViewModel
    {
        public SelectList SearchEngineSelectList { get; set; }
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