using System;
using AutoMapper;
using EPiServer;

namespace Ericsson.Core.MappingProfiles
{
    public class OptimizelyTypeMappingProfile : Profile
    {
        public OptimizelyTypeMappingProfile()
        {
            CreateMap<Url, Uri>().ConstructUsing(url => new Uri(url.Uri.ToString()));
        }
    }
}