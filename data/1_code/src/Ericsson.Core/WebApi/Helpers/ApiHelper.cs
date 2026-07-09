using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Core.WebApi.Models;
using Ericsson.Core.WebApi.Models.Authorization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using Ericsson.Core.Models.Blocks.Forms.Validators;
using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Helpers
{
    public class ApiHelper : IApiHelper
    {
        protected readonly IWebsiteLogger _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiHelper(IWebsiteLogger logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public AuthorizationResult ExtractAuthorizationResponseToModel(HttpResponseMessage response)
        {
            try
            {
                var model = new AuthorizationResult();
                var responseString = response.Content.ReadAsStringAsync();
                var responseObject = JObject.Parse(responseString.Result);
                var serializedResponse = JsonConvert.SerializeObject(responseObject);
                if (!string.IsNullOrWhiteSpace(serializedResponse))
                {
                    model.Response = JsonConvert.DeserializeObject<AuthorizationResponse>(serializedResponse);
                }

                model.Succeeded = true;
                return model;
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return new AuthorizationResult()
                {
                    ResponseError = $"Get authorize result error: {ex.Message}",
                    Succeeded = false
                };
            }
            return null;
        }

        public virtual string Base64Encode(string plainText)
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        /// <summary>
        /// Validate captcha from client request. 
        /// </summary>
        /// <param name="verifyUrl">Defined url from captcha provider</param>
        /// <param name="secretKey">Provided secret key from captcha provider</param>
        /// <param name="response">Response value from client to verify</param>
        /// <returns></returns>
        public ReCaptchaResponse ValidateCaptcha(string verifyUrl, string secretKey, string response)
        {
            try
            {
                using var httpClient = _httpClientFactory.CreateClient(Global.GlobalHttpClientName);

                var formContent = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("secret", secretKey),
                    new KeyValuePair<string, string>("response", response)
                });

                using var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, verifyUrl) { Content = formContent };

                var httpResponseMessage = httpClient.Send(httpRequestMessage);

                if (httpResponseMessage is { IsSuccessStatusCode: true })
                {
                    var jsonData = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    var result = JsonConvert.DeserializeObject<ReCaptchaResponse>(jsonData);

                    return result;
                }
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }

            return null;
        }
    }
}