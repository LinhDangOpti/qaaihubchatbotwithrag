using EPiServer.Shell.ViewComposition;
using Ericsson.Core;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization
{
    [Component(PlugInAreas = "/episerver/cms/assets",
        Categories = "cms",
        SortOrder = 1000,
        AllowedRoles = Global.CmsRole.AuthorizedAdmin,
        WidgetType = "ericssonwidgets/metadata/keywordsupportor",
        Title = "Metadata Supporter")]
    public class MetadataSupporterPluginDefinition
    {
    }
}