using System.Collections.Generic;
using System.Threading.Tasks;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis;
using Ericsson.Core.WebApi.Models.Service;

namespace Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices
{
    public interface IBusinessPortalFeedService
    {
        Task<List<UserPortalProfile>> GetUserPortalProfilesAsync(string userSignum);
        Task<CommunitiesFeedSharepointSites> GetMyCommunitiesFeedAsync(GetMyCommunitiesFeedInput input);
        Task<IList<ExtranetSitesDocsResponseModel>> GetMyCommunitiesSiteDocumentsAsync(GetMyCommunitiesFeedSiteDocsInput input);
        Task<object> UpdateEcdCountryCompanyAsync(UpdateEcdCountryCompanyInput input);
        Task<EcdCustomerProfile> MapCustomerEcdCompanyAsync(string userSignum);
        Task<InsertChatbotLogResponse> InsertChatbotLogAsync(ChatbotLogInput input);
        Task<GetMyToolsReadModel> GetMyToolsAsync(string signum);
        Task<List<Core.WebApi.Models.Service.Application>> GetAllApplicationList();
    }
}
