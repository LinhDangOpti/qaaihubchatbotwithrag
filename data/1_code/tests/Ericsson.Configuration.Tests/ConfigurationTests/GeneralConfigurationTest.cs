using NUnit.Framework;

namespace Ericsson.Configuration.Tests.ConfigurationTests;

[TestFixture]
public class GeneralConfigurationTest : ConfigurationTestsBase<GeneralConfiguration>
{
    private GeneralConfiguration _actual;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Setup(); // Call the base class Setup method
        _actual = new GeneralConfiguration(_configuration);
    }

    [Test]
    public void Constructor_ShouldBindPropertiesCorrectly_FromConfiguration()
    {
        Assert.That(_actual.SchedulerUseFindSearch, Is.True);
        Assert.That(_actual.ServicesRequiringAuthorizationCall,
            Is.EqualTo(
                "pcatStructureApi,pcatDetailApi,NotificationsFeed,CommunitiesFeed,FeaturedContentsFeed,ApplicationListFeed,AllApplicationListFeed,CustomerServiceRequestFeed,UserProfile,EcdUserProfile,qaCustomerServiceRequestFeed,UpdateEcdNopId,UpdateEcdCountryCompany,EriDocDocumentDetailApi,EriDocDocumentDownloadApi,ReadNotifications,ExtranetSitesDocInfo,InsertChatbotLog,GetLastVisitedApp,MarketplacePartnerListApi,MarketplaceProductListApi,MarketplaceCategoryListApi,UserProfileFromIdm,AllApplications,ReadCommunitiesFeed,GstSearchApi,GstAutocompleteApi,GstClickTrackingApi"));
        Assert.That(_actual.WordPerMinuteEstimateNumber, Is.EqualTo(300));
        Assert.That(_actual.VisibleHostnamePart,
            Is.EqualTo(
                "www.ericsson.com,www.ericsson.ca,www.ericssonlg.com,ericssonfederaltechnologiesgroup.com,www.6gutforum.org"));
        Assert.That(_actual.KoreaSiteId, Is.EqualTo(510187));
        Assert.That(_actual.NumberOfMonths, Is.EqualTo(6));
        Assert.That(_actual.SwaggerEnabled, Is.True);
        Assert.That(_actual.CookieListInfoApi,
            Is.EqualTo("https://delivery.consentmanager.net/delivery/cookieinfo.php?cdid={0}&api=json"));
    }
}