using AutoMapper;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis;

namespace Ericsson.Core.MappingProfiles
{
    /// <summary>
    /// Map business profile get from API to view model
    /// </summary>
    public class BusinessPortalFeedProfile : Profile
    {
        public BusinessPortalFeedProfile()
        {
            CreateMap<GetMyToolsResponse, GetMyToolsReadModel>();
            CreateMap<GetLastVisitedAppResponse, LastVisitedAppReadModel>();
            CreateMap<MyToolResponse, MyToolReadModel>();
        }
    }
}