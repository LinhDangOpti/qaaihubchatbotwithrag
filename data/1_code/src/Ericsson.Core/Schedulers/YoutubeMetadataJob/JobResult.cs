using System.Collections.Generic;
namespace Ericsson.Core.Schedulers.YoutubeMetadataJob
{
    public class JobResult
    {
        public List<string> SuccessUpdatedContentIds = [];
        public List<string> FailedUpdatedContentIds = [];
    }
}