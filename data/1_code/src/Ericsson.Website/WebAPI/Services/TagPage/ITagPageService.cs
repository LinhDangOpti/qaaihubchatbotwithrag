using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Paging;
using Ericsson.Core.WebApi.Models.TagPage;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using System.Collections.Generic;

namespace Ericsson.Website.WebAPI.Services.TagPage
{
    public interface ITagPageService
    {
        public ListWithPagingModel<PublicContentModel> BuildApiModel(TagPageRequest tagPageRequest,
            bool shouldCache = true);

        public PagedResultModel<PublicContentPage> GetRelatedTagsContent(string requestCacheKey, int pageSize,
            int pageNum, IList<int> contentTypeTags, IList<int> locationTags, int categoryId);
    }
}
