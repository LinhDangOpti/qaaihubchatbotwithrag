using System;
using System.Collections.Generic;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.WebApi.Models.GenericList;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;

namespace Ericsson.Website.WebAPI.Services.GenericList
{
    public interface IGenericListingService
    {
        public ListWithPagingModel<PublicContentModel> BuildApiModel(GenericListingRequest genericListingRequest, GenericListPage curentPage, bool shouldCache = true);

        public PagedResultModel<PublicContentPage> SearchData(GenericListingRequest genericListingRequest,
            GenericListPage curentPage);
        public PagedResultModel<PublicContentPage> SearchData(string requestCacheKey, int rootNodeId, IList<int> contentTypeTags,
            IList<int> contentInternalTags, IList<int> categoryTags, IList<int> marketTags, string searchText, bool enablePodcastRss, int pageSize = 5, int pageNum = 1, DateTime? fromDate = null, DateTime? toDate = null);
    }
}
