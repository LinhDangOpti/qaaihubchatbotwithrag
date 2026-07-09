using EPiServer.Core;
using Ericsson.Website.Plugins.IncludeFeedbackToPage.ViewModels;
using System;
using System.Collections.Generic;
namespace Ericsson.Website.Plugins.IncludeFeedbackToPage.Helpers
{
    public interface IIncludeFeedbackToPageHelper
    {
        IEnumerable<LanguagePage> GetAllLanguagePages(string rootId);
        IEnumerable<T> GetDescendentContentsInLanguages<T>(ContentReference rootLink, Func<T, bool> filter = null) where T : IContentData;
        void Log(int rootPageId, string username, bool isExcluded, List<string> updatedIds, List<ErrorPage> errorPages,
            List<string> notChangedIds, string waitingTime, string executeTime);
    }
}