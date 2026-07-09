using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Filters;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using System.Linq;
using System.Security.Claims;

namespace Ericsson.Website.Initialization
{
    /// <summary>
    /// This initialization module provides handlers for content security events.
    /// </summary>
    /// <seealso cref="EPiServer.Framework.IInitializableModule" />
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class ContentLanguageSettingsEventsInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            ContentLanguageSettingRepository.ContentLanguageSettingSaved += ContentLanguageSettingRepository_ContentLanguageSettingSaved;
        }

        private void ContentLanguageSettingRepository_ContentLanguageSettingSaved(object sender, ContentLanguageSettingEventArgs e)
        {
            
        }

        

        public void Preload(string[] parameters)
        {
        }

        public void Uninitialize(InitializationEngine context)
        {
            ContentLanguageSettingRepository.ContentLanguageSettingSaved -= ContentLanguageSettingRepository_ContentLanguageSettingSaved;
        }
    }
}