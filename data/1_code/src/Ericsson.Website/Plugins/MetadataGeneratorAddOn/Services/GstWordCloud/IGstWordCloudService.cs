using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.GstWordCloud
{
    public interface IGstWordCloudService
    {
        Task<object> GenerateWordCloud(IList<WordCloudRequestDetail> request, CancellationToken cancellationToken);
    }
}