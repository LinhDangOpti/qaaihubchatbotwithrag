using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;

[assembly: UserSecretsId("5193ef05-9616-45f6-98c3-8a84471df28a")]
namespace Ericsson.Website
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureCmsDefaults()
                .ConfigureLogging(logging =>
                {
                    logging.AddSerilog();
                })
                .UseSerilog((context, services, loggerConfiguration) =>
                {
                    loggerConfiguration
                        .ReadFrom.Configuration(context.Configuration);
                    if (context.HostingEnvironment.IsDevelopment())
                    {

                        loggerConfiguration.WriteTo.File(
                            @"App_Data\myapp.txt",
                            fileSizeLimitBytes: 1_000_000,
                            rollOnFileSizeLimit: true,
                            shared: true,
                            flushToDiskInterval: TimeSpan.FromSeconds(30));
                    }
                    else
                    {
                        loggerConfiguration
                            .WriteTo.ApplicationInsights(services.GetService<TelemetryConfiguration>(), TelemetryConverter.Traces)
                            .WriteTo.AzureApp(Serilog.Events.LogEventLevel.Error);
                    }
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
