using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.ScheduledJobs;
using Ericsson.Website.Plugins.WebExperimentationMassEditPlugins.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Plugins.WebExperimentationMassEditPlugins
{
    public static class DependencyRegistration
    {
        public static void AddWebExperimentationMassEditPlugin(this IServiceCollection services)
        {
            services.AddScoped<WebExperimentationMassEditService>();
            services.AddScoped<WebExperimentationMassEditJobLogger>();
        }
    }
}
