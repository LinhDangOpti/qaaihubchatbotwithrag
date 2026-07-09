using AutoMapper;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Ericsson.Website.Plugins.PlpSearchBoosters.Controllers.Models;

namespace Ericsson.Website.Plugins.PlpSearchBoosters
{
    public class PlpBoosterMappingProfile : Profile
    {
        public PlpBoosterMappingProfile()
        {
            CreateMap<PlpBoosterReadModel, PlpBoosterViewModel>(MemberList.Source);
            CreateMap<PrioritizedLandingPage, PlpBoosterReadModel>();
            CreateMap<PaginationOutput<PlpBoosterReadModel>,PaginationOutput<PlpBoosterViewModel>>();
        }
    }
}
