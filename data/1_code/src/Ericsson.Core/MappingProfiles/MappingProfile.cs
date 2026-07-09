using AutoMapper;
using EPiServer.Core;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities.RecentlyChangedContents;

namespace Ericsson.Core.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RecentlyChangedContent, RecentlyChangedContentReadModel>().ForMember(_ => _.ContentLink,
                opt => opt.MapFrom(_ => new ContentReference(_.ContentId)));
            CreateMap<RecentlyChangedContentWriteModel, RecentlyChangedContent>();
        }
    }
}