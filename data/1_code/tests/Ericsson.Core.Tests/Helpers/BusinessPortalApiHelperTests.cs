using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core.Business;
using Ericsson.Core.Helpers;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Ericsson.Core.Tests.Helpers
{
    public class BusinessPortalApiHelperTests
    {
        [SetUp]
        public void Setup()
        {
            var ebusinessConfiguration = new EbusinessConfiguration(new ConfigurationManager())
            {
                NotificationsFeed = "NotificationsFeed_Url",
                CommnunitiesFeed = "CommnunitiesFeed_Url",
                FeaturedContentsFeed = "FeaturedContentsFeed_Url",
                ApplicationListFeed = "ApplicationListFeed_Url",
                AllApplicationListFeed = "AllApplicationListFeed_Url",
                CustomerServiceRequestFeed = "CustomerServiceRequestFeed_Url",
                UserProfile = "UserProfile_Url",
                EcdUserProfile = "EcdUserProfile_Url",
                EcdUpdateNopId = "EcdUpdateNopId_Url",
                EcdUpdateCountryCompany = "EcdUpdateCountryCompany_Url",
                ReadNotifications = "ReadNotifications_Url",
                ExtranetSitesDocInfo = "ExtranetSitesDocInfo_Url",
                InsertChatbotLog = "InsertChatbotLog_Url",
                AllApplications = "AllApplications_Url",
                ReadCommunitiesFeed = "ReadCommunitiesFeed_Url",
                TokenUrl = "Token_Url",
                ClientId = "Client_Id",
                ClientSecret = "Client_Secret",
                CSRClientId = "CRClient_Id",
                CSRClientSecret = "CRClient_Secret"
            };

            var mockServiceProvider = new Mock<IServiceProvider>();
            mockServiceProvider.Setup(x => x.GetService(typeof(EbusinessConfiguration))).Returns(ebusinessConfiguration);
            
            ServiceLocator.SetServiceProvider(mockServiceProvider.Object);
        }
        
        [Test]
        public void Encrypt_Should_Work_Correctly()
        {
            var input = new
            {
                Text = "EBALKOR",
                Salt = "324E3FE81E5BFCC9",
            };
            string expect = "XdWnRcmsgEEMYEHRLsfImw==";
            string actual = BusinessPortalApiHelper.EncryptForUri(input.Text, input.Salt);

            Assert.That(actual, Is.EqualTo(expect));
        }

        [Test]
        public async Task Decrypt_Should_Work_Correctly()
        {
            var input = new
            {
                Text = "XdWnRcmsgEEMYEHRLsfImw==",
                Salt = "324E3FE81E5BFCC9",
            };
            string expect = "EBALKOR";
            string actual = await BusinessPortalApiHelper.DecryptAsync(input.Text, input.Salt);

            Assert.That(actual, Is.EqualTo(expect));
        }

        [Test]
        public void GetApiConfiguration_Should_Return_NotificationsFeed_Url()
        {
            var input = ApiServices.NotificationsFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual.TokenCacheKey, Is.Not.Null);
            Assert.That(actual.ClientId, Is.Not.Null);
            Assert.That(actual.ClientSecret, Is.Not.Null);
            Assert.That(actual.ApiKey, Is.Not.Null);
            
            Assert.AreEqual(actual.BaseAddress, "NotificationsFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.NotificationsFeed.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_CommunitiesFeed_Url()
        {
            var input = ApiServices.CommunitiesFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "CommnunitiesFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.CommunitiesFeed.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_FeaturedContentsFeed_Url()
        {
            var input = ApiServices.FeaturedContentsFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "FeaturedContentsFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.FeaturedContentsFeed.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_ApplicationListFeed_Url()
        {
            var input = ApiServices.ApplicationListFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "ApplicationListFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.ApplicationListFeed.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_AllApplicationListFeed_Url()
        {
            var input = ApiServices.AllApplicationListFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "AllApplicationListFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.AllApplicationListFeed.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_CustomerServiceRequestFeed_Url()
        {
            var input = ApiServices.CustomerServiceRequestFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.ClientId, "CRClient_Id");
            Assert.AreEqual(actual.ClientSecret, "CRClient_Secret");
            Assert.AreEqual(actual.BaseAddress, "CustomerServiceRequestFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.CustomerServiceRequestFeed.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_UserProfile_Url()
        {
            var input = ApiServices.UserProfile;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "UserProfile_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.UserProfile.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_EcdUserProfile_Url()
        {
            var input = ApiServices.EcdUserProfile;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "EcdUserProfile_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.EcdUserProfile.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_UpdateEcdNopId_Url()
        {
            var input = ApiServices.UpdateEcdNopId;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "EcdUpdateNopId_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.UpdateEcdNopId.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_UpdateEcdCountryCompany_Url()
        {
            var input = ApiServices.UpdateEcdCountryCompany;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "EcdUpdateCountryCompany_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.UpdateEcdCountryCompany.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_ReadNotifications_Url()
        {
            var input = ApiServices.ReadNotifications;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "ReadNotifications_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.ReadNotifications.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_ExtranetSitesDocInfo_Url()
        {
            var input = ApiServices.ExtranetSitesDocInfo;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.RequestUri, "ExtranetSitesDocInfo_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.ExtranetSitesDocInfo.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_InsertChatbotLog_Url()
        {
            var input = ApiServices.InsertChatbotLog;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.RequestUri, "InsertChatbotLog_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.InsertChatbotLog.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_AllApplications_Url()
        {
            var input = ApiServices.AllApplications;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "AllApplications_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.AllApplications.ToString());
        }
        
        [Test]
        public void GetApiConfiguration_Should_Return_ReadCommunitiesFeed_Url()
        {
            var input = ApiServices.ReadCommunitiesFeed;
            
            var actual = BusinessPortalApiHelper.GetApiConfiguration(input);
            
            Assert.AreEqual(actual.BaseAddress, "ReadCommunitiesFeed_Url");
            Assert.AreEqual(actual.ApiService, ApiServices.ReadCommunitiesFeed.ToString());
        }
    }
}
