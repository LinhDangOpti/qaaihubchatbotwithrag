using AutoMapper;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using System;

namespace Ericsson.Infrastructure.Repository.HostnameMappings
{
    public class CdnSwitcherMappingProfile : Profile
    {
        public CdnSwitcherMappingProfile()
        {
            CreateMap<HostnameMapping, HostnameMappingReadModel>(MemberList.Source).AddTransform<DateTime>(x => DateTime.SpecifyKind(x, DateTimeKind.Utc));
            CreateMap<HostnameMappingAddInput, HostnameMapping>(MemberList.Source);
            CreateMap<HostnameMappingUpdateInput, HostnameMapping>(MemberList.Source);
            CreateMap<HostnameMapping, HostnameMapping>(MemberList.Source);
        }
    }
}
