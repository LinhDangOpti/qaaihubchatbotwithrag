using EPiServer.Data.Dynamic;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using System;
using System.Linq;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting
{
    [ServiceConfiguration(typeof(IMetadataSettingService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class MetadataSettingService : IMetadataSettingService
    {
        private readonly ILogger _logger = LogManager.GetLogger(typeof(MetadataSettingService));

        public MetadataSettingModel GetSettingModel(bool createIfMissing = true)
        {
            var existedModel = GetMetaGeneratorData();
            if (existedModel != null)
            {
                return existedModel;
            }

            if (createIfMissing)
            {
                existedModel = UpdateOrCreateSettings(MetadataSettingModel.CreateDefault());
            }
            
            return existedModel;
        }

        public MetadataGeneratorDDSSetting GetMetaGeneratorData()
        {
            var dds = typeof(MetadataGeneratorDDSSetting).GetOrCreateStore();
            var existedModel = dds.LoadAll<MetadataGeneratorDDSSetting>().FirstOrDefault();
            return existedModel;
        }

        public MetadataGeneratorDDSSetting UpdateOrCreateSettings(MetadataSettingModel settings)
        {
            try
            {
                var dds = typeof(MetadataGeneratorDDSSetting).GetOrCreateStore();
                var dbConfiguration = settings.CreateDatabaseSettings();
                var existedModel = GetMetaGeneratorData();

                if (existedModel != null)
                {
                    dbConfiguration.Id = existedModel.Id;
                }

                dds.Save(dbConfiguration);
                return dbConfiguration;
            }
            catch (Exception e)
            {
                _logger.Error($"Metadata Plugin Error", e);
                return null;
            }
        }
    }
}