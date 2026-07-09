using EPiServer.Shell;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
	public class MenuItemPageUIDescriptor : UIDescriptor<MenuItemPage>
	{
		public MenuItemPageUIDescriptor() : base("epi-iconSharedBlock")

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

    [UIDescriptorRegistration]
    public class MenuSubItemPageUIDescriptor : UIDescriptor<MenuSubItemPage>
    {
        public MenuSubItemPageUIDescriptor() : base("epi-iconContextMenu")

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

    [UIDescriptorRegistration]
    public class MenuPlaceholderPageUIDescriptor : UIDescriptor<MenuPlaceholderPage>
    {
        public MenuPlaceholderPageUIDescriptor() : base("epi-iconFolder")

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