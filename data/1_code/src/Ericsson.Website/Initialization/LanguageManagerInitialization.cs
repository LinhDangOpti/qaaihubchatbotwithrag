using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Labs.LanguageManager.Business;
using EPiServer.ServiceLocation;
using Ericsson.Website.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Initialization;

[InitializableModule]
public class LanguageManagerInitialization : IConfigurableModule
{
    public void Initialize(InitializationEngine context)
    {
    }

    public void Uninitialize(InitializationEngine context)
    {
    }

    public void ConfigureContainer(ServiceConfigurationContext context)
    {
        context.Services.Intercept<ILanguageBranchManager>((locator, defaultManager) => new EricssonLanguageBranchManager(defaultManager));
    }
}