#nullable enable
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Schedulers.ContentMailOwnerJobs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs.Services
{
    /// <summary>
    /// Update mail owner service
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseMailOwnerService<T> : IContentOwnerMailService where T : BaseMailOwnerMapping
    {
        protected IContentRepository ContentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();

        protected IContentVersionRepository ContentVersionRepository = ServiceLocator.Current.GetInstance<
            IContentVersionRepository>();

        protected IContentTypeRepository ContentTypeRepository =
            ServiceLocator.Current.GetInstance<IContentTypeRepository>();

        protected Action<string>? MessageHandler = _ => { };

        protected CancellationToken CancellationToken;

        /// <summary>
        /// Current Job mode settings information
        /// </summary>
        protected abstract T Settings { get; }

        /// <summary>
        /// Content mail owner job setting information
        /// </summary>
        protected ContentOwnerMailDds ContentOwnerMailDds { get; set; }

        protected void OnMessage(string message)
        {
            MessageHandler?.Invoke(message);
        }

        protected BaseMailOwnerService(ContentOwnerMailDds contentOwnerMailDds)
        {
            ContentOwnerMailDds = contentOwnerMailDds ??
                                  throw new Exception("Setting for content owner job is not config yet");
        }

        public UpdateMailOwnerResult PopulateContentMail(Action<string>? onMessage = null,
            CancellationToken cancellationToken = default)
        {
            MessageHandler = onMessage;
            CancellationToken = cancellationToken;
            ThrowIfCancellationRequested();
            ValidateSettings();
            return UpdateContentOwner();
        }

        /// <summary>
        /// Run update mail owner for page corresponding with current service job settings
        /// </summary>
        /// <returns>Update mail owner results</returns>
        protected UpdateMailOwnerResult UpdateContentOwner()
        {
            var result = new UpdateMailOwnerResult
            {
                MailOwnerMapping = Settings
            };
            var pages = GetUpdatePages();
            foreach (var page in pages)
            {
                var updateResults = GetUpdatePageResults(page);
                result.UpdatePageResults.AddRange(updateResults);
            }

            return result;
        }

        /// <summary>
        /// Make sure settings is valid
        /// </summary>
        /// <exception cref="Exception"></exception>
        protected virtual void ValidateSettings()
        {
            ThrowIfCancellationRequested();
            if (Settings == null)
            {
                throw new Exception("Setting for content owner job is not config yet");
            }

            var rootRef = new ContentReference(Settings.RootId);
            if (ContentReference.IsNullOrEmpty(rootRef))
            {
                throw new Exception("Root must be set");
            }
        }

        protected UpdatePageResult GetUpdatePageResult(PublicContentPage page, string newMail)
        {
            var updateDetailResult = new UpdatePageResult()
            {
                UpdatePage = page,
                UpdateState = UpdateMailOwnerState.None
            };

            if (page.ContentOwnerEmail?.Equals(newMail, StringComparison.InvariantCultureIgnoreCase) == true)
            {
                updateDetailResult.UpdateState = UpdateMailOwnerState.Success;
                return updateDetailResult;
            }

            ThrowIfCancellationRequested();
            if (page.ModifiedContent(p => p.ContentOwnerEmail = newMail, out var errorMessage, keepModifiedDate: true))
            {
                updateDetailResult.UpdateState = UpdateMailOwnerState.Success;
            }
            else
            {
                updateDetailResult.Message = errorMessage;
                updateDetailResult.UpdateState = UpdateMailOwnerState.Error;
            }

            OnMessage($"Update content {updateDetailResult}");
            return updateDetailResult;
        }

        /// <summary>
        /// Get all page that satisfy job mode settings
        /// </summary>
        /// <returns>List pages that satisfy job mode settings</returns>
        protected IEnumerable<PublicContentPage> GetUpdatePages()
        {
            var rootRef = new ContentReference(Settings.RootId);
            var descendantRefs = new List<ContentReference>()
            {
                rootRef
            };

            if (Settings.IncludeSubItems)
            {
                descendantRefs.AddRange(ContentRepository.GetDescendents(rootRef));
            }

            var descendantItems = ContentRepository.GetItems(descendantRefs, LanguageSelector.MasterLanguage())
                .OfType<PublicContentPage>();

            if (Settings.ContentTypeIds.Any() != true)
            {
                return descendantItems;
            }

            // filter out all page that not in available content types of job mode settings
            return descendantItems.Where(page => Settings.ContentTypeIds.Contains(page.ContentTypeID));
        }

        /// <summary>
        /// Get list update page result information of specific page - master or language version or both
        /// </summary>
        /// <param name="page">page that run update mail owner</param>
        /// <returns>List update result information - might include language version or master version</returns>
        protected abstract IList<UpdatePageResult> GetUpdatePageResults(PublicContentPage page);

        protected void ThrowIfCancellationRequested()
        {
            if (CancellationToken.IsCancellationRequested)
            {
                OnMessage("Stop of job was call.");
            }

            CancellationToken.ThrowIfCancellationRequested();
        }
    }
}