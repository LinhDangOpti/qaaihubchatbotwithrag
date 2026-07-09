using EPiServer.Shell;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
	public class PlaceholderPageUIDescriptor : UIDescriptor<PlaceholderPage>
	{
		public PlaceholderPageUIDescriptor() : base(ContentTypeCssClassNames.Container)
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