using AutoMapper;
using Ericsson.Application.Contracts.DatabaseExecutor.KalturaVideo;
using Ericsson.Website.Reports.VideoWithKalturaId.ViewModels;

namespace Ericsson.Website.Initialization.AutoMapper;

public class EricssonWebAutoMapperProfile : Profile
{
    public EricssonWebAutoMapperProfile()
    {
        CreateMap<KalturaVideoDto, VideoWithKaltura>();
    }
}