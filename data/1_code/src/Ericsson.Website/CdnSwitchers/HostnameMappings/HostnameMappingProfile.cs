using AutoMapper;
using Ericsson.Core.Services.Interfaces.CdnSwitchers;
using System;
using System.Linq.Expressions;

namespace Ericsson.Website.CdnSwitchers.HostnameMappings
{
    // Map profile from update service
    public class HostnameMappingProfile : Profile
    {
        public HostnameMappingProfile()
        {
            CreateMap<HostnameMappingUpdateModel, HostnameMappingUpdateInput>(MemberList.Source)
                .AddTransform(TrimString());
            CreateMap<HostnameMappingAddModel, HostnameMappingAddInput>(MemberList.Source)
                .AddTransform(TrimString());
        }

        private static Expression<Func<string, string>> TrimString()
        {
            return s => s == null ? s : s.Trim();
        }
    }
}
