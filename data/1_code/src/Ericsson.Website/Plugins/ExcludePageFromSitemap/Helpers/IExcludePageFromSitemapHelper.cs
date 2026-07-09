using System;
using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Website.Plugins.ExcludePageFromSitemap.ViewModels;

namespace Ericsson.Website.Plugins.ExcludePageFromSitemap.Helpers
{
    public interface IExcludePageFromSitemapHelper
    {
        IEnumerable<LanguagePage> GetAllLanguagePages(string rootId);

        IEnumerable<T> GetDescendentContentsInLanguages<T>(ContentReference rootLink, Func<T, bool> filter = null) where T : IContentData;

        void Log(int rootPageId, string username, bool isExcluded, List<string> updatedIds, List<ErrorPage> errorPages,
            List<string> notChangedIds, string waitingTime, string executeTime);
    }
}