using EPiServer.Shell;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
	public class SitePageDataUIDescriptor : UIDescriptor<SitePageData>
	{
		public SitePageDataUIDescriptor()
		{
			DefaultView = CmsViewNames.AllPropertiesView;
		}
	}
}