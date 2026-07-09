#nullable enable
using EPiServer.Core;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs.Services
{
    /// <summary>
    /// Switch mail owner service
    /// switch mail from one to another mail
    /// </summary>
    // [ServiceConfiguration(typeof(BaseMailOwnerService<SwitchMailOwner>), Lifecycle = ServiceInstanceScope.Scoped)]
    public class SwitchMailOwnerService : BaseMailOwnerService<SwitchMailOwner>
    {
        protected override SwitchMailOwner Settings
        {
            get
            {
                if (ContentOwnerMailDds.SwitchMailOwnerConfig == null)
                {
                    throw new Exception("Setting for switch mail is not set yet");
                }
                return ContentOwnerMailDds.SwitchMailOwnerConfig;
            }
        }

        public SwitchMailOwnerService(ContentOwnerMailDds contentOwnerMailDds) : base(contentOwnerMailDds)
        {
        }

        protected override void ValidateSettings()
        {
            base.ValidateSettings();
            if (Settings.OldMail.Equals(Settings.NewMail, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception("New mail must be different from old mail");
            }
        }

        protected override IList<UpdatePageResult> GetUpdatePageResults(PublicContentPage page)
        {
            var pageInfo = GetContentInfo(page);
            CancellationToken.ThrowIfCancellationRequested();
            OnMessage($"Starting get information for content {pageInfo}");
            var result = new List<UpdatePageResult>();
            if (Settings.ApplyForMasterVersion)
            {
                result.Add(GetPageResult(page));
            }

            if (!Settings.ApplyForLanguageVersion)
            {
                return result;
            }
            foreach (var language in page.ExistingLanguages.Where(p => !p.Equals(page.Language)))
            {
                CancellationToken.ThrowIfCancellationRequested();
                OnMessage($"Getting language {language} for content {pageInfo}");
                var languagePage = page.GetPageLanguage(language.Name);
                if (languagePage is not PublicContentPage publicContentPage)
                {
                    continue;
                }
                CancellationToken.ThrowIfCancellationRequested();
                var updateDetailResult = GetPageResult(publicContentPage);
                result.Add(updateDetailResult);
                OnMessage(updateDetailResult.ToString());
            }

            return result;

        }

        /// <summary>
        /// Check if page should update mail owner to another or not
        /// </summary>
        /// <param name="publicContentPage">page need to check</param>
        /// <returns>true if page was published and has mail owner equal to current settings mail switch from</returns>
        private bool IsValidPageMail(PublicContentPage publicContentPage)
        {
            return publicContentPage.Status == VersionStatus.Published && (publicContentPage.ContentOwnerEmail ?? string.Empty).Equals(Settings.OldMail,
                StringComparison.InvariantCultureIgnoreCase);
        }

        private string GetContentInfo(PublicContentPage page)
        {
            return $"{page.Name} - {page.ContentLink} - {page.Language}";
        }

        private UpdatePageResult GetPageResult(PublicContentPage publicContentPage)
        {
            CancellationToken.ThrowIfCancellationRequested();
            var pageInfo = GetContentInfo(publicContentPage);
            UpdatePageResult updateDetailResult;
            // make sure we load latest version of page - might be draft version if existed otherwise published version will be loaded
            // this step will prevent updating all draft page, it mean only published page will be updated
            OnMessage($"Loading latest content of {pageInfo}");
            var latestContent = publicContentPage.LoadLatestContent();
            if (!IsValidPageMail(latestContent))
            {
                updateDetailResult = new UpdatePageResult()
                {
                    UpdatePage = latestContent,
                    UpdateState = UpdateMailOwnerState.None
                };
            }
            else
            {
                updateDetailResult = GetUpdatePageResult(latestContent, Settings.NewMail);
            }

            return updateDetailResult;
        }

    }
}