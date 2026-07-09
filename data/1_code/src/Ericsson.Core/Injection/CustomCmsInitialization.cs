using System.Linq;
using EPiServer.Cms.Shell.UI.Configurations;
using EPiServer.Cms.Shell.UI.Rest.Internal;
using EPiServer.Cms.Shell.UI.Service.Internal;
using EPiServer.DataAccess.Internal;
using EPiServer.Enterprise;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Initialization.Internal;
using EPiServer.ServiceLocation;
using Ericsson.Core.Injection.Core.PropertyConverters;
using Ericsson.Core.Injection.Shell;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Injection
{
    /// <summary>
    /// Custom and intercept cms service due to specific business requirement that doesn't support by default
    /// </summary>
    [InitializableModule]
    [ModuleDependency(typeof(CmsDataInitialization))]
    public class CustomCmsInitialization : IConfigurableModule
    {
        public void ConfigureContainer(ServiceConfigurationContext context)
        {

            // need to intercept origin ReferencedContentResolver of cms to handle case get all contents that has property list and exist link to specific content
            context.Services.AddTransient<ReferencedContentResolver, CustomReferencedContentResolver>();
            context.Services.AddTransient<LazyPropertyValueLoader, CustomLazyPropertyValueLoader>();
            context.Services.Remove(context.Services.FirstOrDefault(x =>
                x.ImplementationType == typeof(BrokenLinkValidationService)));
            
            context.Services.Intercept<IDataExporter>((provider, exporter) =>
            {
                var httpContextAccessor = provider.GetService<IHttpContextAccessor>();
                if (CustomDefaultDataExporter.IsInSingleCopyMode(httpContextAccessor.HttpContext))
                {
                    return new CustomDefaultDataExporter(exporter, httpContextAccessor);
                }

                return exporter;
            });
        }

        public void Initialize(InitializationEngine context)
        {
        }
        public void Uninitialize(InitializationEngine context)
        {
        }
    }
}
