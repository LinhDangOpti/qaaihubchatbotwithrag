using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting
{
    public interface IMetadataSettingService
    {
        MetadataSettingModel GetSettingModel(bool createIfMissing = true);
        MetadataGeneratorDDSSetting UpdateOrCreateSettings(MetadataSettingModel settings);
        MetadataGeneratorDDSSetting GetMetaGeneratorData();
    }
}
