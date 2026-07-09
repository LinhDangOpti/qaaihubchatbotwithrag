#nullable enable
using System.Linq;
using EPiServer.Data.Dynamic;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Dds.RecentlyChangedContents;

namespace Ericsson.Core.Services.RecentlyChangedContents
{
    [ServiceConfiguration(serviceType: typeof(IRecentlyChangedDdsService), Lifecycle = ServiceInstanceScope.Scoped)]
    public class RecentlyChangedDdsService : IRecentlyChangedDdsService
    {
        protected DynamicDataStore DdsStore => typeof(RecentlyChangedContentsDdsSettings).GetOrCreateStore();
        private readonly ILogger _logger = LogManager.GetLogger(typeof(RecentlyChangedDdsService));
        public RecentlyChangedContentsDdsSettings GetOrCreateSetting()
        {
            try
            {
                var existedItem = DdsStore.LoadAll<RecentlyChangedContentsDdsSettings>().FirstOrDefault();
                if (existedItem == null)
                {
                    existedItem = RecentlyChangedContentsDdsSettings.Default();
                    SaveSetting(existedItem);
                }

                return existedItem;
            }
            catch (System.Exception e)
            {

                _logger.Error("get recently dds settings error", e);
                return RecentlyChangedContentsDdsSettings.Default();
            }

        }

        public RecentlyChangedContentsDdsSettings? SaveSetting(RecentlyChangedContentsDdsSettings updateSettings)
        {
            try
            {
                var existedItem = DdsStore.LoadAll<RecentlyChangedContentsDdsSettings>().FirstOrDefault();
                if (existedItem != null)
                {
                    updateSettings.Id = existedItem.Id;
                }
                DdsStore.Save(updateSettings);
                return updateSettings;
            }
            catch (System.Exception e)
            {
                _logger.Error("Update recently dds settings error", e);
                return null;
            }

        }
    }
}
