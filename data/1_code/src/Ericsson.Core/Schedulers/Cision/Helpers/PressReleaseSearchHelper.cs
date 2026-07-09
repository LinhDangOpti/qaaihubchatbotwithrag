using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Filters;
using EPiServer.Find;
using EPiServer.Find.Cms;
using EPiServer.Find.Framework;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Schedulers.Cision.Interfaces;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Ericsson.Configuration;

namespace Ericsson.Core.Schedulers.Cision.Helpers
{
    /// <summary>
    /// The implementation of IPressReleaseSearchHelper interface. This class is used to search for all press release pages in CMS by publish date & language.
    /// </summary>
    /// <seealso cref="Ericsson.Core.Schedulers.Cision.Interfaces.IPressReleaseSearchHelper" />
    public class PressReleaseSearchHelper: IPressReleaseSearchHelper
    {
        private readonly ICisionVariable _variable;
        private readonly IWebsiteLogger _logger;
        private readonly IPageCriteriaQueryService _pageCriteriaQueryService;
        private readonly GeneralConfiguration _generalConfiguration;
        private readonly IContentRepository _contentRepository;

        public PressReleaseSearchHelper(ICisionVariable variable, IWebsiteLogger logger, 
            IPageCriteriaQueryService pageCriteriaQueryService,
            GeneralConfiguration generalConfiguration, 
            IContentRepository contentRepository)
        {
            _variable = variable;
            _logger = logger;
            _pageCriteriaQueryService = pageCriteriaQueryService;
            _generalConfiguration = generalConfiguration;
            _contentRepository = contentRepository;
        }   

        /// <summary>
        /// Searches the press release pages by publish date & language.
        /// </summary>
        /// <param name="container">The container.</param>
        /// <param name="startImportDateUtc">The start import date UTC.</param>
        /// <returns></returns>
        public List<PressReleasePage> SearchPressReleasePages(ContentReference container, DateTime startImportDateUtc)
        {
            // Check if the scheduler jobs are configured to use Find search
            if (_generalConfiguration.SchedulerUseFindSearch)
            {
                try
                {
                    IContentResult<PressReleasePage> pressReleasePages;
                    var result = new List<PressReleasePage>();

                    var skip = 0;
                    var pageLength = 1000;

                    // CET time should be ignored as we are now having all dates in UTC from Feed
                    // and to avoid any confusions on delay in publishing the feed to the site
                    var request = SearchClient.Instance.Search<PressReleasePage>(Language.None)
                        .Filter(x => x.Ancestors().Match(container.ID.ToString()))
                        .Filter(d => d.StartPublish.InRange(startImportDateUtc, DateTime.MaxValue));
                    do
                    {
                        pressReleasePages = request.Skip(skip).Take(pageLength).GetContentResult();
                        skip += pageLength;
                        result.AddRange(pressReleasePages.Select(s => s));
                    } while (pressReleasePages.Count() >= pageLength);

                    return result;
                }
                catch (WebException ex)
                {
                    // If Find Service is unavailable => this catch block will fall through to database search operation.
                    _logger.Error(ex, "Find service is unavailable at this moment, Press Release Search Helper will switch to database search");
                }
            }

            // If the scheduler jobs are not configured to use Find search, use database search
            var criterias = new PropertyCriteriaCollection
            {
                new PropertyCriteria
                {
                    Condition = CompareCondition.Equal,
                    Name = "PageTypeID",
                    Type = PropertyDataType.PageType,
                    Value = _variable.PressReleasePageTypeId.ToString(),
                    Required = true
                },
                new PropertyCriteria
                {
                    Condition = CompareCondition.GreaterThan,
                    Name = "PageStartPublish",
                    Type = PropertyDataType.Date,
                    Value = startImportDateUtc.ToString(),
                    Required = true
                }
            };

            var languageBranchRepo = ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();
            var enabledLanguageBranch = languageBranchRepo.ListEnabled();
            var returnList = new List<PressReleasePage>();
            foreach (var language in enabledLanguageBranch)
            {
                returnList.AddRange(_pageCriteriaQueryService.FindAllPagesWithCriteria(container as PageReference, criterias, language.LanguageID, 
                    new LanguageSelector(language.LanguageID)).Cast<PressReleasePage>());
            }

            return returnList;
        }

        public List<PressReleasePage> GetPressReleasePages(ContentReference container, string id, string language)
        {
            try
            {
                var descendents = _contentRepository.GetDescendents(container)?
                    .Select(x => _contentRepository.Get<PageData>(x))
                    .Where(x => x is PressReleasePage page && page.GUID == id && ((ILocalizable)page).Language.Name == language)
                    .Cast<PressReleasePage>()
                    .ToList();

                return descendents;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unable to cast language when get press release page");
            }

            return null;

        }
    }
}
