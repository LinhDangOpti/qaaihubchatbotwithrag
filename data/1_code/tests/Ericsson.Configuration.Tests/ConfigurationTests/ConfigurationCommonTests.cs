using Ericsson.Configuration.Global;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

public class EridocConfigurationTests : ConfigurationTestsBase<EridocConfiguration>;

public class CisionfigurationTests : ConfigurationTestsBase<CisionConfiguration>;

public class EbusinessConfigurationTests : ConfigurationTestsBase<EbusinessConfiguration>
{
    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("ClientSecret");
        _propertiesOnPaaSPortal.Add("CSRClientSecret");
    }
}

public class GlobalSectionTests : ConfigurationTestsBase<GlobalSection>;

public class GraphConfigurationTests : ConfigurationTestsBase<GraphConfiguration>;

public class ChatbotConfigurationTests : ConfigurationTestsBase<ChatbotConfiguration>;

public class UtmConfigurationTests : ConfigurationTestsBase<UtmConfiguration>;

public class AssetsConfigurationTests : ConfigurationTestsBase<AssetsConfiguration>;

public class MarketplaceConfigurationTests : ConfigurationTestsBase<MarketplaceConfiguration>
{
    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("MarketplaceClientSecret");
        _propertiesOnPaaSPortal.Add("MarketplaceCategoryListFeed");
    }
}

public class PcatConfigurationTests : ConfigurationTestsBase<PcatConfiguration>
{
    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("PcatClientSecret");
    }
}

public class QbankApiServiceConfigurationTests : ConfigurationTestsBase<QbankApiServiceConfiguration>;