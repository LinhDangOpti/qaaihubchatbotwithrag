using EPiServer;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using EPiServer.Web.Routing;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Blocks.Submenu;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
namespace Ericsson.Website.Controllers.Blocks
{
    public class SubmenuBlockComponent(IPageRouteHelper pageRouteHelper, IContentLoader contentLoader) : AsyncBlockComponentBase<SubmenuBlock>
    {
        protected override Task<IViewComponentResult> InvokeComponentAsync(SubmenuBlock currentContent)
        {
            var currentPageContentId = pageRouteHelper.Page.ContentLink.ID;
            var model = new SubmenuBlockViewModel(currentContent)
            {
                SubmenuItemViewModels = currentContent.SubmenuItems.Select(item => MapToViewModel(item, currentPageContentId))
            };
            return base.ViewComponentResultAsync(currentContent, model);
        }
        
        private SubmenuItemViewModel MapToViewModel(LinkItem item, int currentPageContentId)
        {
            var linkedContent = item.LinkResolver.Service.Route(new UrlBuilder(item.Href));
            return new SubmenuItemViewModel
            {
                Text = item.Text,
                Url = linkedContent?.GetFriendlyUrl(),
                IsActive = IsActiveSubmenuItem(linkedContent, currentPageContentId),
            };
        }

        private bool IsActiveSubmenuItem(IContent linkedContent, int currentPageContentId)
        {
            if (linkedContent == null)
            {
                return false;
            }

            if (linkedContent.ContentLink.ID == currentPageContentId)
            {
                return true;
            }

            // For EventHubPage, the submenu item should NOT be marked active when flag property is not ticked.
            // Unlike other pages, active state does not propagate to descendants. (ticket #14343)
            if (linkedContent is EventHubPage {IncludeChildrenInActiveSession: false})
            {
                return false;
            }
            
            var childContentRefs = contentLoader.GetDescendents(linkedContent.ContentLink).ToList();
            return childContentRefs.Any(childContentRef => childContentRef.ID == currentPageContentId);
        }
    }
}