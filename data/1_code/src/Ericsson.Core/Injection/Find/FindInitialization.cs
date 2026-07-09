using EPiServer.DataAccess.Internal;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Initialization.Internal;
using EPiServer.ServiceLocation;
using Ericsson.Core.Injection.Core.PropertyConverters;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Injection.Find
{
    [InitializableModule]
    [ModuleDependency(typeof(CmsDataInitialization))]
    public class FindInitialization : IConfigurableModule
    {
        public static string GetWordCloudFieldIndex(int index)
        {
            return $"WordCloud_{index}$$string";
        }
        
        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            context.Services.Configure<FindOptions>(options =>
            {
                options.IndexQueueInterval = 5;
                options.IndexQueueRetryInterval = 10;
            });
            // intercept the ContentChangedEventStore of FIND INDEX service to CustomContentChangedEventStore which make sure 
            // index service will get latest content before it update index
            context.Services.AddSingleton<CustomContentChangedEventStore>();
            context.Services.AddSingleton<ContentChangedEventStore>(provider => provider.GetInstance<CustomContentChangedEventStore>());
            
        }

        public void Initialize(InitializationEngine context)
        {
        }
        public void Uninitialize(InitializationEngine context)
        {
        }
    }
}
