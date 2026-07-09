using Ericsson.Configuration;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.ViewModels.Blocks;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Ericsson.Core;

namespace Ericsson.Website.Controllers.Blocks
{
    [Route("[controller]")]
    public class PressReleaseSubscriptionFormBlockComponent : Controller
    {
        private readonly IWebsiteLogger Logger;
        private readonly CisionConfiguration _cisionConfiguration;
        private readonly IHttpClientFactory _httpClientFactory;

        public PressReleaseSubscriptionFormBlockComponent(
            IWebsiteLogger logger,
            CisionConfiguration cisionConfiguration, 
            IHttpClientFactory httpClientFactory)
        {
            Logger = logger;
            _cisionConfiguration = cisionConfiguration;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Subscribe action, use to subscribe press release by sending request to Cision
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        [ValidateCaptcha]
        public async Task<IActionResult> Subscribe(PressReleaseSubscriptionFormBlockViewModel model)
        {
            try
            {
                // Validate model
                if (ModelState.IsValid)
                {
                    // Prepare data
                    var uniqueIdentifier = _cisionConfiguration.AllIdentifier;
                    if (model.RegulatoryPRs)
                        uniqueIdentifier = _cisionConfiguration.RegulatoryIdentifier;

                    var replyLanguage = _cisionConfiguration.ReplyLanguage;
                    var language = _cisionConfiguration.SubscribeForLanguage;
                    var endpoint = _cisionConfiguration.Endpoint;

                    // Send request to Cision
                    var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);
                    var formValues = new List<KeyValuePair<string, string>>
                    {
                        new("subscriptionUniqueIdentifier", uniqueIdentifier),
                        new("replyLanguage", replyLanguage),
                        new("language", language),
                        new("email", model.Email ?? string.Empty),
                        new("name", model.FullName ?? string.Empty),
                        new("companyName", model.Company ?? string.Empty)
                    };
                    
                    using var content = new FormUrlEncodedContent(formValues);
                    
                    var response = await httpClient.PostAsync(endpoint, content);
                    
                    var responseContent = await response.Content.ReadAsStringAsync();
                    
                    if (response.StatusCode == HttpStatusCode.OK && responseContent.Trim() == "Success")
                        return Json(new { success = 1 });
                }
            }
            catch (Exception e)
            {
                Logger.Error(e, string.Empty);
            }

            return Json(new { success = 0 });
        }
    }
}