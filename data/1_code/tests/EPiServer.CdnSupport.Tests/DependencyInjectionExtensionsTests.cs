using EPiServer.Core.Routing;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EPiServer.CdnSupport.Tests;

public class DependencyInjectionExtensionsTests
{
    protected IConfiguration _configuration;
    protected AssetsConfiguration _mockAssetsConfiguration;

    [SetUp]
    public void Setup()
    {
        _configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
        _mockAssetsConfiguration = new AssetsConfiguration(_configuration);
    }

    [Test]
    public void AddCdnSupport_ShouldAddCdnSupportOptionsToServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddCdnSupport(options => options.MaxAge = TimeSpan.FromSeconds(3600));

        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<CdnSupportOptions>>().Value;

        Assert.That(options, Is.Not.Null);
        Assert.That(options.MaxAge, Is.EqualTo(TimeSpan.FromSeconds(3600)));
    }

    [Test]
    public void AddCdnSupport_ShouldConfigureCdnSupportOptions_WhenOptionsActionIsProvided()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddSingleton(Mock.Of<IContextModeResolver>());
        services.AddSingleton(Mock.Of<IContentLoader>());
        services.AddSingleton(_mockAssetsConfiguration);

        void OptionsAction(CdnSupportOptions options) => options.MaxAge = TimeSpan.FromSeconds(7200);

        // Act
        services.AddCdnSupport(OptionsAction);

        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<CdnSupportOptions>>().Value;
        Assert.That(options.MaxAge, Is.EqualTo(TimeSpan.FromSeconds(7200)));

        // Verify that other services are registered
        Assert.That(serviceProvider.GetService<CacheHeaderPreProcessor>(), Is.Not.Null);
        Assert.That(serviceProvider.GetService<UrlRewriter>(), Is.Not.Null);
        Assert.That(serviceProvider.GetService<IRoutedContentEvaluator>(), Is.Not.Null);
    }
}