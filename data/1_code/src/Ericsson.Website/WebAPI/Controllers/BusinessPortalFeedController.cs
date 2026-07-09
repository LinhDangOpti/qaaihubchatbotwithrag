using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using EPiServer.Web.Mvc.Html;
using EPiServer.Web.Routing;
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.ContentAreaToStringRenderers;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Graph.Helpers;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models.BusinessPortals;
using Ericsson.Website.WebApi.Helpers;
using Ericsson.Website.WebApi.Models;
using Ericsson.Website.WebApi.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Xml.Linq;
using EPiServer.Find.Helpers.Text;
using Ericsson.Core.Business;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices.ExtranetApis;

namespace Ericsson.Website.WebApi.Controllers
{
    [Authorize(Roles = "Authenticated")]
    public class BusinessPortalFeedController : BaseApiController
    {
        private const string SoapRequestFormat =
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?><soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\"><soapenv:Body>{0}</soapenv:Body></soapenv:Envelope>";

        private const string SharepointHostName = "ericsson.sharepoint.com";

        private readonly IHttpClientHelper<Ebiz> _httpClientHelper;
        private readonly IHttpClientHelper<Csr> _csrClientHelper;
        private readonly IWebsiteCache _websiteCache;
        private readonly IWebsiteLogger _websiteLogger;
        private readonly IBusinessPortalFeedService _businessPortalFeedService;
        private readonly ISettingRepository _settingRepository;
        private readonly IContentRepository _contentRepository;
        private readonly IUrlResolver _urlResolver;
        private readonly EbusinessConfiguration _configuration;
        private readonly IGraphSdkHelper _graphSdkHelper;
        private readonly LocalizationService _localizationService;
        private readonly IContentAreaToStringRenderer _contentAreaToStringRender;

        public BusinessPortalFeedController(
            IHttpClientHelper<Ebiz> httpClientHelper,
            IHttpClientHelper<Csr> csrClientHelper,
            IWebsiteLogger websiteLogger,
            IBusinessPortalFeedService businessPortalFeedService,
            ISettingRepository settingRepository,
            IContentRepository contentRepository,
            IUrlResolver urlResolver,
            EbusinessConfiguration configuration,
            IGraphSdkHelper graphSdkHelper,
            LocalizationService localizationService,
            IContentAreaToStringRenderer contentAreaToStringRender,
            ICachingProviderFactory cachingProviderFactory)
        {
            _httpClientHelper = httpClientHelper;
            _csrClientHelper = csrClientHelper;
            _websiteCache = cachingProviderFactory.Create();
            _websiteLogger = websiteLogger;
            _businessPortalFeedService = businessPortalFeedService;
            _settingRepository = settingRepository;
            _contentRepository = contentRepository;
            _urlResolver = urlResolver;
            _configuration = configuration;
            _graphSdkHelper = graphSdkHelper;
            _localizationService = localizationService;
            _contentAreaToStringRender = contentAreaToStringRender;
        }

        #region APIs

        [Route("api/portal/userProfile")]
        [HttpGet]
        public async Task<object> GetUserProfile()
        {
            var userName = BusinessPortalApiHelper.EncryptForUri(User.Identity.Name, _configuration.EncryptionKey);
            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.UserProfile);
            apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, userName);

            var result = new PortalDataApiModel<object>()
            {
                Result = false
            };

            try
            {
                var data = await _httpClientHelper.Get<object>(apiConfig);
                result.Data = data;
                result.Result = data != null;
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);
        }

        [Route("api/portal/communitiesFeed")]
        [HttpGet]
        public async Task<ActionResult<PortalDataApiModel<CommunitiesFeedSharepointSites>>>
            CommunitiesFeedSharepointSites()
        {
            var result = new PortalDataApiModel<CommunitiesFeedSharepointSites>
            {
                Result = false,
            };

            try
            {
                result.Data = await _businessPortalFeedService.GetMyCommunitiesFeedAsync(new GetMyCommunitiesFeedInput
                {
                    InternalEmail = User.Identity.GetInternalEmailFromClaims(),
                    MsalAccountId = User.GetMsalAccountId(),
                });
                result.Result = true;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, $"{nameof(CommunitiesFeedSharepointSites)} Error");
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);
        }

        [Route("api/portal/communitiesFeed/siteDocuments")]
        [HttpPost]
        public async Task<ActionResult<PortalDataApiModel<CommunitiesFeedSharepointSites>>>
            CommunitiesFeedGetSiteDocuments([FromBody] GetMyCommunitiesFeedSiteDocsInput input)
        {
            var result = new PortalDataApiModel<IList<ExtranetSitesDocsResponseModel>>
            {
                Result = false,
            };

            try
            {
                result.Data = await _businessPortalFeedService.GetMyCommunitiesSiteDocumentsAsync(input);
                result.Result = true;
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, $"{nameof(CommunitiesFeedGetSiteDocuments)} Error");
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);
        }

        [Route("api/portal/communitiesFeed/SharepointSiteInfo")]
        [HttpGet]
        public async Task<object> CommunitiesFeedSharepointSiteInfo(string siteId)
        {

            // Call Graph API for the list of site
            var result = new PortalDataApiModel<object>
            {
                Result = false
            };

            var graphClient = _graphSdkHelper.GetAuthenticatedClient((ClaimsIdentity)User.Identity);
            try
            {
                var data = await graphClient.GetUserSharepointSiteInformation(siteId);
                result.Data = data;
                result.Result = true;
            }
            catch (ServiceException e)
            {
                switch (e.Error.Code)
                {
                    case "Request_ResourceNotFound":
                    case "ResourceNotFound":
                    case "ErrorItemNotFound":
                    case "itemNotFound":
                        result.ErrorMessage = $"Sharepoint site Id '{siteId}' was not found.";
                        break;
                    default:
                        result.ErrorMessage = $"An unknown error has occurred: {e.Message}";
                        break;
                }
            }

            return Ok(result);
        }

        [Route("api/portal/communitiesFeed/userPhoto")]
        [HttpGet]
        public async Task<string> GetUserPictureBase64(string email)
        {
            try
            {
                var graphClient =
                    _graphSdkHelper.GetAuthenticatedClient((ClaimsIdentity) User.Identity, "profile openid email");

                return await graphClient.GetUserPictureBase64(email);
            }
            catch (Exception e)
            {
                switch (e.Message)
                {
                    case "EmailIsNull":
                        return JsonConvert.SerializeObject(new { Message = "Email address cannot be null." }, Formatting.Indented);
                    default:
                        // If picture not found, return the default image.
                        return "data:image/svg+xml;base64,PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiPz4NCjwhRE9DVFlQRSBzdmcgIFBVQkxJQyAnLS8vVzNDLy9EVEQgU1ZHIDEuMS8vRU4nICAnaHR0cDovL3d3dy53My5vcmcvR3JhcGhpY3MvU1ZHLzEuMS9EVEQvc3ZnMTEuZHRkJz4NCjxzdmcgd2lkdGg9IjQwMXB4IiBoZWlnaHQ9IjQwMXB4IiBlbmFibGUtYmFja2dyb3VuZD0ibmV3IDMxMi44MDkgMCA0MDEgNDAxIiB2ZXJzaW9uPSIxLjEiIHZpZXdCb3g9IjMxMi44MDkgMCA0MDEgNDAxIiB4bWw6c3BhY2U9InByZXNlcnZlIiB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciPg0KPGcgdHJhbnNmb3JtPSJtYXRyaXgoMS4yMjMgMCAwIDEuMjIzIC00NjcuNSAtODQzLjQ0KSI+DQoJPHJlY3QgeD0iNjAxLjQ1IiB5PSI2NTMuMDciIHdpZHRoPSI0MDEiIGhlaWdodD0iNDAxIiBmaWxsPSIjRTRFNkU3Ii8+DQoJPHBhdGggZD0ibTgwMi4zOCA5MDguMDhjLTg0LjUxNSAwLTE1My41MiA0OC4xODUtMTU3LjM4IDEwOC42MmgzMTQuNzljLTMuODctNjAuNDQtNzIuOS0xMDguNjItMTU3LjQxLTEwOC42MnoiIGZpbGw9IiNBRUI0QjciLz4NCgk8cGF0aCBkPSJtODgxLjM3IDgxOC44NmMwIDQ2Ljc0Ni0zNS4xMDYgODQuNjQxLTc4LjQxIDg0LjY0MXMtNzguNDEtMzcuODk1LTc4LjQxLTg0LjY0MSAzNS4xMDYtODQuNjQxIDc4LjQxLTg0LjY0MWM0My4zMSAwIDc4LjQxIDM3LjkgNzguNDEgODQuNjR6IiBmaWxsPSIjQUVCNEI3Ii8+DQo8L2c+DQo8L3N2Zz4NCg==";
                }
            }
        }
        
        [Route("api/portal/readCommunitiesFeed")]
        [HttpPost]
        public async Task<object> ReadCommunitiesFeed(CommunitiesFeed input) 
        {

            var result = new PortalDataApiModel<CommunitiesFeedResponse>()
            {
                Result = false
            };

            try
            {
                var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.ReadCommunitiesFeed);
                apiConfig.RequestUri = apiConfig.BaseAddress;

                var data = new CommunitiesFeed()
                {
                    Id = BusinessPortalApiHelper.EncryptForUri(input.Id, _configuration.EncryptionKey),
                };

                var json = JsonConvert.SerializeObject(data);

                var response = await _httpClientHelper.PostAsJson<CommunitiesFeedResponse>(apiConfig, json);

                if (response != null)
                {
                    result.Data = JsonConvert.DeserializeObject<CommunitiesFeedResponse>(response);
                    result.Result = result.Data != null;
                }
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, $"{nameof(ReadCommunitiesFeed)} Error");
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);

        }

        [Route("api/portal/CustomerServiceRequests")]
        [HttpGet]
        public async Task<object> CustomerServiceRequests()
        {
            var userName = User.Identity.Name;
            var result = new PortalDataApiModel<object>()
            {
                Result = false
            };

            try
            {
                var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.CustomerServiceRequestFeed);
                apiConfig.RequestUri = apiConfig.BaseAddress;
                apiConfig.MediaType = "text/xml";

                var postData = new ZcsrApiWorklistX
                {
                    ItMessage = new ItMessage
                    {
                        Items = new List<MessageItem>
                        {
                            new MessageItem()
                        }
                    },
                    IvInputWorklist = new IvInputWorklist
                    {
                        Item = new WorklistItem { AttrName = "USER", Sign = "I", Option = "EQ", Low = userName }
                    }
                };

                var namespaces = new Dictionary<string, string>
                {
                    { "urn", "urn:sap-com:document:sap:soap:functions:mc-style" }
                };
                var serializedPostData = postData.ToXmlString(namespaces);
                var postXml = string.Format(SoapRequestFormat, serializedPostData);

                var xmlResponse = await _csrClientHelper.PostAsXml<ZcsrApiWorklistXResponse>(apiConfig, postXml);

                // Attempt to parse soap xml response.
                // First, get the soap body
                var xDoc = XDocument.Load(new StringReader(xmlResponse));
                var bodyText = xDoc.Descendants((XNamespace)"http://schemas.xmlsoap.org/soap/envelope/" + "Body")
                    .First().FirstNode.ToString();

                // Attempt to parse with XML serializer
                var csrResponse = bodyText.XmlDeserializeFromString(typeof(ZcsrApiWorklistXResponse));

                result.Result = true;
                result.Data = csrResponse;
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);
        }

        [Route("api/portal/notificationsFeed")]
        [HttpGet]
        public async Task<object> GetNotificationsFeed(int accountId)
        {
            // Retrieve user name
            var userName = User.Identity.Name;
            var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.NotificationsFeed);
            apiConfig.RequestUri = string.Format(
                apiConfig.BaseAddress,
                BusinessPortalApiHelper.EncryptForUri(userName, _configuration.EncryptionKey),
                BusinessPortalApiHelper.EncryptForUri(accountId.ToString(), _configuration.EncryptionKey));

            // Retrieve settings page & get the notification external link
            var notificationLink = _settingRepository.SiteSettings?.NotificationUrl;

            var result = new PortalDataApiModel<object>()
            {
                Result = false
            };

            try
            {
                var data = await _httpClientHelper.Get<object>(apiConfig);
                result.Data = data;
                if (!string.IsNullOrWhiteSpace(notificationLink))
                {
                    var dynamic = (dynamic)result.Data;
                    try
                    {
                        dynamic["notificationURL"] = string.Format(notificationLink, accountId);
                        result.Data = dynamic;
                    }
                    catch (Exception)
                    {
                        // Empty catch phrase to fallback to API returned URL incase the notification link in settings page is empty or invalid.
                    }
                }
                result.Result = data != null;
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);
        }

        [Route("api/portal/readNotifications")]
        [HttpPost]
        public async Task<object> ReadNotifications(Notification input)
        {
            var userName = User.Identity.Name;

            var result = new PortalDataApiModel<ReadNotificationResponse>()
            {
                Result = false
            };

            try
            {
                var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.ReadNotifications);
                apiConfig.RequestUri = apiConfig.BaseAddress;

                var data = new Notification
                {
                    BulletinId = BusinessPortalApiHelper.EncryptForUri(input.BulletinId, _configuration.EncryptionKey),
                    AccountId = BusinessPortalApiHelper.EncryptForUri(input.AccountId, _configuration.EncryptionKey),
                    Signum = BusinessPortalApiHelper.EncryptForUri(userName, _configuration.EncryptionKey)
                };

                var json = JsonConvert.SerializeObject(data);

                var response = await _httpClientHelper.PostAsJson<ReadNotificationResponse>(apiConfig, json);

                if (response != null)
                {
                    result.Data = JsonConvert.DeserializeObject<ReadNotificationResponse>(response);
                    result.Result = result.Data != null;
                }
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
            }

            return Ok(result);

        }

        /// <summary>
        /// Gets the application list for the specified logged-in user.
        /// </summary>
        /// <param name="userName">The username.</param>
        /// <returns></returns>
        [Route("api/portal/applicationList")]
        [HttpGet]
        public async Task<ActionResult<GetMyToolsReadModel>> GetApplicationList()
        {
            var myTools = await _businessPortalFeedService.GetMyToolsAsync(User.Identity.ToClaimsIdentity().GetSignum());

            //Strip HTML and truncate application description
            var appLauncherIndex = -1;
            MyToolReadModel appLauncher = null;
            for (var i = 0; i < myTools.ToolList.Count; i++)
            {
                if (!string.IsNullOrEmpty(myTools.ToolList[i].Link) && 
                    !string.IsNullOrEmpty(_settingRepository.SiteSettings.ManageApplicationLink) &&
                    myTools.ToolList[i].Link.Equals(_settingRepository.SiteSettings.ManageApplicationLink))
                {
                    appLauncherIndex = i;
                    appLauncher = myTools.ToolList[i];
                }
                
                var cleanDesc = myTools.ToolList[i].Description.StripHtml();

                myTools.ToolList[i].Description = cleanDesc;
            }

            //Move app launcher to the bottom
            if (appLauncherIndex != -1)
            {
                myTools.ToolList.RemoveAt(appLauncherIndex);
                myTools.ToolList.Add(appLauncher);
            }
            
            return myTools;
        }

        [AllowAnonymous]
        [Route("api/portal/headerFooterFeed")]
        [HttpGet]
        public IActionResult GetHeaderFooterFeed()
        {
            var model = new BusinessPortalNavigationFeedModel
            {
                AccountReport = new NavigationFeedModel(),
                ProfileMenuLinks = new List<NavigationFeedModel>(),
                Header = GetDotComMegaMenu(),
                Footer = GetFooter()
            };

            var settingPage = _settingRepository.SiteSettings;

            if (settingPage != null)
            {
                model.AccountReport.LinkUrl = settingPage.AccountReportLink != null ? ModelConversionHelper.BuildAbsoluteUrl(Url.ContentUrl(settingPage.AccountReportLink)) : null;
                model.AccountReport.LinkText = _localizationService.GetString("/ebusiness/profilemenu/accountreportlink");

                if (settingPage.ProfileMenuLinks != null && settingPage.ProfileMenuLinks.Count > 0)
                {
                    foreach (var link in settingPage.ProfileMenuLinks)
                    {
                        model.ProfileMenuLinks.Add(new NavigationFeedModel
                        {
                            LinkText = link.Text,
                            LinkUrl = ModelConversionHelper.BuildAbsoluteUrl(Url.ContentUrl(link.Href))
                        });
                    }
                }
            }

            return Ok(new { results = model });
        }

        #endregion

        #region Private Methods

        private IList<NavigationFeedModel> GetDotComMegaMenu()
        {
            var startPage = _contentRepository.Get<PublicContentPage>(ContentReference.StartPage);

            var topNavigationModel = MenuHelpers.GetMegaMenu(startPage);

            IList<NavigationFeedModel> data = new List<NavigationFeedModel>();

            int colOrder = 1;

            foreach (var item in topNavigationModel.AllItems)
            {
                NavigationFeedModel itemFeedModel = new NavigationFeedModel
                {
                    LinkText = item.Title,
                    LinkUrl = ModelConversionHelper.BuildAbsoluteUrl(MenuHelpers.GetMenuLink(item)),
                    ColumnNumber = colOrder,
                    IsMoreMenu = item.IsMoreMenu,
                    IsTabularDesign = item.IsTabularDesign,
                    SubItems = ModelConversionHelper.PopulateSubMenuItem(item.SubItems, false)
                };

                data.Add(itemFeedModel);

                colOrder++;
            }

            return data;
        }

        private FooterFeedModel GetFooter()
        {
            var settingPage = _settingRepository.SiteSettings;

            FooterFeedModel footerFeedModel = null;

            if (settingPage != null)
            {
                footerFeedModel = new FooterFeedModel
                {
                    FirstColumnTitle = settingPage.FooterColumn1Heading,
                    FirstColumnLinks = settingPage.FooterColumn1Links?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(_urlResolver.GetUrl(x.Href))
                    }).ToList(),
                    SecondColumnTitle = settingPage.FooterColumn2Heading,
                    SecondColumnLinks = settingPage.FooterColumn2Links?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(_urlResolver.GetUrl(x.Href))
                    }).ToList(),
                    ThirdColumnTitle = settingPage.FooterColumn3Heading,
                    ThirdColumnLinks = settingPage.FooterColumn3Links?.Select(x => new LinkItemModel
                    {
                        Text = x.Text,
                        Link = ModelConversionHelper.BuildAbsoluteUrl(_urlResolver.GetUrl(x.Href))
                    }).ToList(),
                    FourthColumnTitle = settingPage.FooterColumn4Heading,
                    FourthColumnLinks = _contentAreaToStringRender.Render(settingPage.FooterColumn4Links),
                    FacebookLink = ModelConversionHelper.GetSocialLinkItemModel(settingPage.FacebookFooterLink, SocialType.Facebook),
                    LinkedinLink = ModelConversionHelper.GetSocialLinkItemModel(settingPage.LinkedinFooterLink, SocialType.LinkedIn),
                    TwitterLink = ModelConversionHelper.GetSocialLinkItemModel(settingPage.TwitterFooterLink, SocialType.Twitter),
                    BottomText = settingPage.FooterBottomText.ConvertFriendlyUrlInXhtmlString(),
                };

            }

            return footerFeedModel;
        }

        #endregion
    }
}