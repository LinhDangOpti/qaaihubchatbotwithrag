using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EPiServer.CdnSupport.Tests;

public class CacheHeaderPreProcessorTests
{
    [Test]
    public void PrepareResponse_ShouldSetCacheHeaders_WhenUserIsNotAuthenticated()
    {
        // Arrange
        var options = Options.Create(new CdnSupportOptions { MaxAge = TimeSpan.FromSeconds(3600) });
        var processor = new CacheHeaderPreProcessor(options);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "testuser"),
            new Claim(ClaimTypes.NameIdentifier, "1")
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var principal = new ClaimsPrincipal(identity);
        
        var context = new DefaultHttpContext
        {
            User = principal
        };
        
        var staticFileResponseContext = new StaticFileResponseContext(context, Mock.Of<IFileInfo>(MockBehavior.Strict))
            {
                Context =
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([
                        new Claim(ClaimTypes.Name, "TestUser"),
                        new Claim(ClaimTypes.AuthenticationMethod, "TestAuthenticationMethod"),
                    ]))
                }
            };

        // Act
        processor.PrepareResponse(staticFileResponseContext);

        // Assert
        var headers = context.Response.GetTypedHeaders();
        Assert.That(headers.CacheControl, Is.Not.Null);
        Assert.That(headers.CacheControl.Public, Is.True);
        Assert.That(headers.CacheControl.MaxAge, Is.EqualTo(TimeSpan.FromSeconds(3600)));

        var cdnCacheControl = context.Response.Headers["CDN-Cache-Control"].ToString();
        Assert.That(cdnCacheControl, Is.EqualTo("public, max-age=3600"));
    }
}