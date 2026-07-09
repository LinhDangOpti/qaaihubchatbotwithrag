using Advanced.CMS.ExternalReviews.DraftContentAreaPreview;
using EPiBootstrapArea.Helpers;
using EPiBootstrapArea.Providers;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using EPiServer.Web.Mvc.Html;
using Microsoft.Extensions.DependencyInjection;
using System;
using InitializationModule = EPiServer.Web.InitializationModule;

namespace EPiBootstrapArea.Initialization
{
    [ModuleDependency(typeof(InitializationModule))]
    [ModuleDependency(typeof(ServiceContainerInitialization))]
    [ModuleDependency(typeof(DraftContentAreaPreviewInitializerInitializer))]
    [InitializableModule]
    public class SetupBootstrapRenderer : IConfigurableModule
    {
        private ServiceConfigurationContext _context;

        void IConfigurableModule.ConfigureContainer(ServiceConfigurationContext context)
        {
            _context = context;

            context.Services.AddSingleton<IDisplayModeFallbackProvider, DisplayModeFallbackDefaultProvider>();
            context.Services.AddSingleton<PropertyRenderer, CustomPropertyRenderer>();
        }

        public void Initialize(InitializationEngine context)
        {
            context.InitComplete += ContextOnInitComplete;
        }

        public void Uninitialize(InitializationEngine context)
        {
            context.InitComplete -= ContextOnInitComplete;
        }

        private void ContextOnInitComplete(object sender, EventArgs eventArgs)
        {
            var allDisplayOptions = DisplayOptionsHelper.GetAllDisplayOptions();
            DisplayOptionsHelper.RegisterDisplayOptions(allDisplayOptions);

            // Due to Advanced External Reviews messed up with registered content area renderer, we must make sure this module is executed
            // after DraftContentAreaPreviewInitializerInitializer and restore the content area renderer to our BootstrapAwareContentAreaRenderer
            _context.Services.Intercept((Func<IServiceProvider, ContentAreaRenderer, ContentAreaRenderer>)((locator, defaultContentAreaRenderer) => new BootstrapAwareContentAreaRenderer()));

        }
    }
}
