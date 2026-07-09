#nullable enable
using AutoMapper;
using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services;
using System;

namespace Ericsson.Infrastructure.Repository.HostnameMappings
{
    public class MappingProfile : Profile
    {
        private const char VALUE_SEPARATOR = '|';

        public MappingProfile()
        {
            CreateMap<WebExperimentationMassEditPluginSettingsDdsModel, WebExperimentationMassEditPluginSettings>(MemberList.Destination)
                .ForMember(destination => destination.PageIds, options => options.MapFrom(source => string.IsNullOrEmpty(source.PageIds) ? Array.Empty<string>() : source.PageIds.Split(VALUE_SEPARATOR, StringSplitOptions.None)));

            CreateMap<SaveSettingsInput, WebExperimentationMassEditPluginSettingsDdsModel>(MemberList.Source)
                .ForMember(destination => destination.PageIds, options => options.MapFrom(source => string.Join(VALUE_SEPARATOR, source.PageIds)));
        }
    }
}
