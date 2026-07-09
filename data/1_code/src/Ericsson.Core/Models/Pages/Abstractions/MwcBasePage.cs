using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Pages.Abstractions
{
    public abstract class MwcBasePage : PublicContentPage, ICustomBreadcrumbRendering, IHasFullWidthContentArea
    {
        [CultureSpecific]
        [AllowedTypes(typeof(SubmenuBlock))]
        public virtual ContentArea SubMenuArea { get; set; }
    }
}