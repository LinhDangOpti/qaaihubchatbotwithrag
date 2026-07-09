using Ericsson.Core.Schedulers.UpdatePlpFlagJobs;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Ericsson.Infrastructure.Repository;
using Ericsson.Website.Plugins.PlpSearchBoosters.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Plugins.PlpSearchBoosters
{
    public static class DependencyRegistration
    {
        public static void AddPlpSearchBoosters(this IServiceCollection services)
        {
            services.AddScoped<IPlpBoosterReadWriteRepository, PlpBoosterReadWriteRepository>();
            services.AddScoped<IPlpBoosterReadRepository, PlpBoosterReadRepository>();
            services.AddScoped<PlpBoosterWriteService>();
            services.AddScoped<PlpBoosterReadService>();
            services.AddScoped<UpdatePlpFlagJobLogger>();
        }
    }
}
