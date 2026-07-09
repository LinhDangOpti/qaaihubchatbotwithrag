#nullable enable
using EPiServer.Core;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs.Models;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Business.Extensions;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs.Services
{
    // [ServiceConfiguration(typeof(BaseMailOwnerService<AddMailOwner>), Lifecycle = ServiceInstanceScope.Scoped)]
    public class AddMailOwnerService : BaseMailOwnerService<AddMailOwner>
    {
        protected override AddMailOwner Settings
        {
            get
            {
                if (ContentOwnerMailDds.AddMailOwnerConfig == null)
                {
                    throw new System.Exception("Setting for add mail is not set yet");
                }
                return ContentOwnerMailDds.AddMailOwnerConfig;
            }
        }

        public AddMailOwnerService(ContentOwnerMailDds contentOwnerMailDds) : base(contentOwnerMailDds)
        {
        }

        protected override void ValidateSettings()
        {
            base.ValidateSettings();
            OnMessage($"Settings Detail : {Settings}");
        }

        protected override IList<UpdatePageResult> GetUpdatePageResults(PublicContentPage page)
        {
            CancellationToken.ThrowIfCancellationRequested();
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

        private bool IsValidPageMail(PublicContentPage publicContentPage)
        {
            return publicContentPage.Status == VersionStatus.Published && string.IsNullOrWhiteSpace(publicContentPage.ContentOwnerEmail);
        }

        private UpdatePageResult GetPageResult(PublicContentPage publicContentPage)
        {
            UpdatePageResult updateDetailResult;
            CancellationToken.ThrowIfCancellationRequested();
            var latestContent = publicContentPage.LoadLatestContent();
            if (!IsValidPageMail(latestContent))
            {
                updateDetailResult = new UpdatePageResult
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