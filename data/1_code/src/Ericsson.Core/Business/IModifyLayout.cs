using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Layouts;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Defines a method which may be invoked by PageContextActionFilter allowing controllers
    /// to modify common layout properties of the view model.
    /// </summary>
    public interface IModifyLayout
    {
        void ModifyLayout(LayoutModel layoutModel, PublicContentPage currentPage);
    }
}
