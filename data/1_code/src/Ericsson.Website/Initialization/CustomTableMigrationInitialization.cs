using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Initialization
{
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class CustomTableMigrationInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            using var serviceScope = context.Locate.Advanced.GetService<IServiceScopeFactory>().CreateScope();
            var dbContext = serviceScope.ServiceProvider.GetRequiredService<EriDbContext>();
            dbContext.Database.Migrate();
        }

        public void Uninitialize(InitializationEngine context)
        {
        }
    }
}