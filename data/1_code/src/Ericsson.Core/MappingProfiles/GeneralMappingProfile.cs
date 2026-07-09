using AutoMapper;
using Ericsson.Core.Models.ViewModels.ImageHotspots;
using Ericsson.Core.Services.Interfaces.QbankApiServices;

namespace Ericsson.Core.MappingProfiles
{
    public class GeneralMappingProfile : Profile
    {
        public GeneralMappingProfile()
        {
            CreateMap<GeometryInfoResponse, HotspotInfoViewModel>();
            CreateMap<Coordinates, HotspotCoordinatesViewModel>();
            CreateMap<GeometryDefinition, HotspotDefinitionViewModel>(MemberList.Source)
                .ForSourceMember(x => x.KalturaVideoId, opt => opt.DoNotValidate())
                .ForSourceMember(x => x.Medias, opt => opt.DoNotValidate());
        }
    }
}