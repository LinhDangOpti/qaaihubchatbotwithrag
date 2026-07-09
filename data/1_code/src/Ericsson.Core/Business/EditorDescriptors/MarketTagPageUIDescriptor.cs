using EPiServer.Shell;
using Ericsson.Core.Models.Pages;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [UIDescriptorRegistration]
    public class MarketTagPageUIDescriptor : UIDescriptor<MarketTagPage>
    {
        public MarketTagPageUIDescriptor() : base()
        {
            DefaultView = CmsViewNames.AllPropertiesView;
            DisabledViews = new List<string> {
                CmsViewNames.OnPageEditView,
                CmsViewNames.PreviewView,
                CmsViewNames.SideBySideCompareView
            };
            PublishView = CmsViewNames.AllPropertiesView;
        }
    }

}