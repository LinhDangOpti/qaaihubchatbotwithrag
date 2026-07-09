using EPiServer.Shell;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
	public class SiteSettingsPageUIDescriptor : UIDescriptor<SiteSettingsPage>
	{
		public SiteSettingsPageUIDescriptor() : base("epi-iconSettings")
		{
            DefaultView = CmsViewNames.AllPropertiesView;
            PublishView = CmsViewNames.AllPropertiesView;
            EnableStickyView = false;
            DisabledViews = new List<string> {
                CmsViewNames.OnPageEditView,
                CmsViewNames.PreviewView
            };
        }
    }
}