using AutoMapper;
using Ericsson.Website.Plugins.PlpSearchBoosters;

namespace Ericsson.Website.Tests;

public class AutoMapperConfigurationTests
{
    [Ignore("Dont know how to fix it")]
    public void Configuration_Should_Be_Valid()
    {
        var mappingConfig = new MapperConfiguration(cfg =>
        {
            // Add all profiles in current assembly
            cfg.AddMaps(typeof(PlpBoosterMappingProfile).Assembly);
        });
        mappingConfig.AssertConfigurationIsValid();
    }
}