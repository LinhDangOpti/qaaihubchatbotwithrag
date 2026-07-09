using System;
using System.ServiceModel.Syndication;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;

namespace Ericsson.Core.Services.Rss
{
    public interface IBlogRssService
    {
        SyndicationFeed CreateSyndicationFeed<T>(PublicContentPage currentPage, PagedResultModel<T> collection, Uri currentUrl, int page = 1) where T : PublicContentPage;
    }
}