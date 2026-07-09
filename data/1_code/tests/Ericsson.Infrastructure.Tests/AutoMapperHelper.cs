using AutoMapper;
using Ericsson.Core.MappingProfiles;

namespace Ericsson.Infrastructure.Tests
{
    public static class AutoMapperHelper
    {
        public static IMapper CreateMapperAndVerifyConfiguration()
        {
            var mappingConfig = new MapperConfiguration(cfg =>
            {
                // Add all profiles in current assembly
                cfg.AddMaps(typeof(BusinessPortalFeedProfile).Assembly);
            });
            mappingConfig.AssertConfigurationIsValid();

            IMapper mapper = mappingConfig.CreateMapper();
            return mapper;
        }
    }
}
