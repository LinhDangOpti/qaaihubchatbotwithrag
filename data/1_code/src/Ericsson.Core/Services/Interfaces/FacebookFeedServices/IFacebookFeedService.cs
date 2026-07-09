using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.FacebookFeedServices
{
    public interface IFacebookFeedService
    {
        Task<List<FacebookPostInfo>> GetPosts(FacebookGetPostsInput input);
    }
}