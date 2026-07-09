using EPiServer.Core;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels;
using Ericsson.Core.Models.ViewModels.Layouts;

namespace Ericsson.Core.Models.Interfaces
{
    /// <summary>
    /// Defines common characteristics for view models for pages, including properties used by layout files.
    /// </summary>
    /// <remarks>
    /// Views which should handle several page types (T) can use this interface as model type rather than the concrete PageViewModel class.
    /// </remarks>
    public interface IPageViewModel<out T> where T : SitePageData
    {
        T CurrentPage { get; }        
        IContent Section { get; set; }
        LayoutModel Layout { get; set; }
        MetaDataModel MetaData { get; set; }
    }
}