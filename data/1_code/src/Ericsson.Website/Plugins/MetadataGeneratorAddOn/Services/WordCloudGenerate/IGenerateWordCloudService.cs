using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Core.Models;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.WordCloudGenerate
{
    public interface IGenerateWordCloudService
    {
        public Task<IList<ContentUpdateMessage>> GenerateWordCloud(IList<UpdateModifiedDateInfo> pagesInfo,
            CancellationToken cancellationToken = default);

        Task<WordCloudRequestDetail> CreateContentRequest(PublicContentPage page,
            CancellationToken cancellationToken);
    }
}