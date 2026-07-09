namespace Ericsson.Core.Services.Interfaces.Caching;

public interface ICachingProviderFactory
{
    IWebsiteCache Create(bool forceCache = false);
}