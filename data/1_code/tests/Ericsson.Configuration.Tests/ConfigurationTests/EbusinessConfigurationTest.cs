using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class EbusinessConfigurationTest : ConfigurationTestsBase<EbusinessConfiguration>
{
    private EbusinessConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new EbusinessConfiguration(_configuration);
    }

    protected override void InitializeIgnoreProperties()
    {
        _propertiesOnPaaSPortal.Add("ClientSecret");
        _propertiesOnPaaSPortal.Add("CSRClientSecret");
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.TokenUrl,
            Is.EqualTo("https://apigwy.ericsson.net/invoke/pub.apigateway.oauth2/getAccessToken"));
        Assert.That(_actual.NotificationsFeed,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/Notifications/{1}/{0}"));
        Assert.That(_actual.CommnunitiesFeed, Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/Community/{0}"));

        Assert.That(_actual.FeaturedContentsFeed,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/FeaturedContents"));
        Assert.That(_actual.ApplicationListFeed,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/AllTools/GetMyToolsWithLastVisited/{0}"));
        Assert.That(_actual.AllApplications, Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/AllTools/"));
        Assert.That(_actual.AllApplicationListFeed,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/AllTools/BySignum/{0}"));
        Assert.That(_actual.CustomerServiceRequestFeed, Is.EqualTo("https://apigwy.ericsson.net/sms-ext/csr-search"));

        Assert.That(_actual.UserProfile, Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/AccountDetails/{0}"));
        Assert.That(_actual.EcdUserProfile, Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/EcdCheck/GetUser/{0}"));
        Assert.That(_actual.EcdUpdateCountryCompany,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/EcdCheck/UpdateCountryCompanyFromECD/{0}"));
        Assert.That(_actual.EcdUpdateNopId,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/EcdCheck/updateECD/{0}/{1}"));
        Assert.That(_actual.ReadNotifications,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/Notifications/ReadNotifications"));

        Assert.That(_actual.ExtranetSitesDocInfo,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/MyCommunity/GetExtranetSitesDocInfo"));
        Assert.That(_actual.InsertChatbotLog,
            Is.EqualTo("https://apigw.ericsson.net/extranet/api/EnetUserLog/InsertChatbotLog"));
        Assert.That(_actual.GetAccountDetailsForNewIDMUserOnBoardEndpoint,
            Is.EqualTo(
                "https://apigwy.ericsson.net/I210214/v1/AccountDetails/GetAccountDetailsForNewIDMUserOnBoard/{0}"));
        Assert.That(_actual.ReadCommunitiesFeed,
            Is.EqualTo("https://apigwy.ericsson.net/I210214/v1/MyCommunities/extranetReadcommunityFromOtherApp/Y"));
        Assert.That(_actual.LoginUrl, Is.EqualTo("https://ebusiness.ericsson.net"));

    }
}