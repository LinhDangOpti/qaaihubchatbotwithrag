using EPiServer.Core;
using EPiServer.Find.ClientConventions;
using EPiServer.Find.Cms;
using EPiServer.Find.Cms.Conventions;
using EPiServer.Find.Framework;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Media;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using EPiServer.Find.Cms.Module;
using Qbank.Connector.EpiCore.Extend.Models;
using ShouldIndexInContentAreaConvention =
    Ericsson.Core.Services.Implementations.Search.ShouldIndexInContentAreaConvention;

namespace Ericsson.Website.Initialization
{
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    [ModuleDependency(typeof(IndexingModule))]
    public class FindIndexerInitialization : IInitializableModule
    {
        private static IWebsiteLogger _logger;

     
        public void Initialize(InitializationEngine context)
        {
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();

            try
            {
                _logger.Information("Configure Epi Find conventions.");
                // NOTE-IMPORTANT: double check that content type is needed for using with Find or not

                // Disable indexing for any content has IndexingDisabled of true
                ContentIndexer.Instance.Conventions.ForInstancesOf<IContent>().ShouldIndex(x => ShouldIndex(x));

                // Include the custom StartPublishDate field
                SearchClient.Instance.Conventions.ForInstancesOf<IContent>()
                    .IncludeField(x => x.EricssonStartPublish());

                SearchClient.Instance.Conventions.ForInstancesOf<ContributorPage>()
                    .IncludeField(s => s.GetHeadingWithFallbackToName());

                // Include the visible Market IDs for each language version
                SearchClient.Instance.Conventions.ForInstancesOf<PublicContentPage>()
                    .IncludeField(x => x.VisibleAssignedMarketIDs())
                    .IncludeField(x => x.SearchEngineVisibility());

                // Remove spaces from hash tags
                SearchClient.Instance.Conventions.ForInstancesOf<PublicContentPage>()
                    .IncludeField(x => x.DisplayHashTags());

                // Read content of pdf and office file which has length < 20MB only
                SearchClient.Instance.Conventions.ForInstancesOf<GenericMedia>()
                    .ExcludeField(x => x.SearchAttachment());
                    // .IncludeField(x => x.SearchGenericMedia());

                // Customize indexing of blocks inside content area
                ContentIndexer.Instance.Conventions.ShouldIndexInContentAreaConvention =
                    new ShouldIndexInContentAreaConvention();

                //Filter by feature in marketplace product page
                SearchClient.Instance.Conventions.NestedConventions.ForInstancesOf<MarketplaceProductPage>()
                    .Add(p => p.ProductFeatures);
                SearchClient.Instance.Conventions.NestedConventions.ForInstancesOf<MarketplaceProductPage>()
                    .Add(p => p.ProductInformation);

                //Index for check an eventPage is future event or not
                SearchClient.Instance.Conventions.ForInstancesOf<EventPage>()
                    .IncludeField(x => x.ConvertEndTimeToSelectedTimeZone());
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Configure Epi Find conventions error");
            }
        }

        public void Uninitialize(InitializationEngine context)
        {
        }

        private bool ShouldIndex(IContent content)
        {
            if (!(content is SitePageData | content is SiteBlockData |
                  content is MediaData) // Recycle-Bin (or non-site content) should not be indexed
                || content is SearchPageBase
                || content is ContentFolder || content is QBankMedia
               )
                return false;

            // Disable Find indexing for all images (some of the images are very large & cause memory limit issue)
            if (content is ImageFile)
            {
                return false;
            }

            // Disable event indexing for product page when it is updated by schedule job
            if (content is ProductPage)
            {
                var currentPrincipal = PrincipalInfo.CurrentPrincipal;
                if (string.Equals(currentPrincipal.Identity.Name,
                        Global.Principals.ServiceAccount, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }


            var isIIndexingDisable = content as IIndexingDisable;

            return isIIndexingDisable == null ? true : isIIndexingDisable.IndexingDisabled == false;
        }
    }
}