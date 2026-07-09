using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Filters;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Security;
using EPiServer.Security.Internal;
using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using System.Linq;

namespace Ericsson.Website.Initialization
{
    /// <summary>
    /// This initialization module provides handlers for content security events.
    /// </summary>
    /// <seealso cref="EPiServer.Framework.IInitializableModule" />
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class ContentSecurityEventsInitialization : IInitializableModule
    {
        /// <summary>The content loader</summary>
        private static IContentLoader _contentLoader;

        private static ContentLocator _contentLocator;

        private static CloudflareConfiguration _cfConfiguration;

        public void Initialize(InitializationEngine context)
        {
            _contentLoader = ServiceLocator.Current.GetInstance<IContentLoader>();
            _contentLocator = ServiceLocator.Current.GetInstance<ContentLocator>();
            _cfConfiguration = ServiceLocator.Current.GetInstance<CloudflareConfiguration>();

            var events = ServiceLocator.Current.GetInstance<IContentSecurityEvents>();
            events.ContentSecuritySaved += Events_ContentSecuritySaved;
        }

        private void Events_ContentSecuritySaved(object sender, ContentSecurityEventArg e)
        {
            if (_cfConfiguration.PurgeEnabled)
            {
                PurgeNode(e.ContentLink);
            }

        }

        public void Preload(string[] parameters)
        {
        }

        public void Uninitialize(InitializationEngine context)
        {
            var events = ServiceLocator.Current.GetInstance<IContentSecurityEvents>();
            events.ContentSecuritySaved -= Events_ContentSecuritySaved;
        }

        public void PurgeNode(ContentReference contentLink)
        {
            if (ContentReference.IsNullOrEmpty(contentLink)) return;

            // Get the content instance being A/B tested
            var content = _contentLoader.Get<IContent>(contentLink);

            if (content == null) return;

            // If page is no longer visible to public => purge the page and all child pages.
            var isPublicContent =
                FilterAccess.QueryDistinctAccessEdit(content, AccessLevel.Read, FallbackPrincipal.AnonymousPrincipal);

            if (isPublicContent) return;

            if (content is PageData pageData)
            {
                TaskHelper.CallScopedAsyncServiceInBackgroundTask<ICdnCacheHelpers>(
                    async (cdnCacheHelper) =>
                    {
                        // This operation could take very long time if editor remove public access from top level pages.
                        var descendants = _contentLocator.GetAll<PublicContentPage>(contentLink);
                        var pages = descendants.Concat(new[] { pageData }).ToList();
                        await cdnCacheHelper.AddToPurgingQueueAsync(pages, null);
                    });
            }
        }
    }
}