using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration;

public class MarketplaceConfiguration
{
    private const string _sectionName = "Marketplace";

    public MarketplaceConfiguration(IConfiguration configuration)
    {
        configuration.GetSection(_sectionName).Bind(this);
    }

    public string MarketplaceTokenUrl { get; set; }
    public string MarketplaceClientId { get; set; }
    public string MarketplaceClientSecret { get; set; }
    public string MarketplaceScope { get; set; }
    public string MarketplacePartnerListFeed { get; set; }
    public string MarketplaceProductListFeed { get; set; }
    public string MarketplaceCategoryListFeed { get; set; }
    public string MarketplaceSendRequestQuote { get; set; }
}