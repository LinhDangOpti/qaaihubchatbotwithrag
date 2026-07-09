using System.Collections.Generic;
using System.Threading;
using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.ChangingIndexValue.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ericsson.Website.Plugins.ChangingIndexValue.Helpers
{
    public interface IChangePageIndexHelpers
    {
        SelectList GetSearchEngineSelectList();

        void StartProcessing(string userName, string parentId, ContentReference containerReference, string fileName,
            string searchEngineVisibility,
            IEnumerable<LanguagePage> listIds, bool applyOnlyChild,
            CancellationToken cancellationToken = default(CancellationToken));

        bool VerifySettings(SiteSettingsPage siteSettingsPage);

        List<PublicContentPage> GetPageByRootId(string rootId, bool checkApplyOnlyChild, int startRec, int pageSize, out int totalRecords);

        IEnumerable<LanguagePage> GetAllLanguagePages(string rootId, bool checkApplyOnlyChild);
    }
}