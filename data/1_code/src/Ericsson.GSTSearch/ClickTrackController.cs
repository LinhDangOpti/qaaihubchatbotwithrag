using EPiServer;
using Ericsson.Configuration.Search;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Remote;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Search;
using Ericsson.GstSearch.Models;

namespace Ericsson.GstSearch
{
    [Route(Consts.TrackSegment)]
    [ApiController]
    public class ClickTrackController : Controller
    {
        private const string ClickLogQueryPattern = "[&|?]target=http.+";
        private const string REDIRECT_HTML_FORMAT = "<!DOCTYPE HTML><html lang='en-US'><head><meta charset='UTF-8'><meta http-equiv='refresh' content='0; url={0}'><script type='text/javascript'>window.location.href='{0}'</script><title>Page Redirection</title></head><body></body></html>";

        private readonly IWebsiteLogger _log;
        private readonly GstSection _config;
        private readonly IRequestSender _requestSender;
        private readonly IGstSearchProvider _gstSearchProvider;

        public ClickTrackController(
            IRequestSender reqSender, 
            IWebsiteLogger logger, 
            GstSection gstConfiguration, 
            IGstSearchProvider gstSearchProvider)
        {
            _requestSender = reqSender;
            _log = logger;
            _config = gstConfiguration;
            _gstSearchProvider = gstSearchProvider;
        }

        [HttpGet]
        [Route(Consts.ClickSegment)]
        public async Task<IActionResult> Get([FromQuery] string target)
        {
            var requestUri = new Uri(Request.GetDisplayUrl());

            var clickQuery = requestUri.Query;
            var validClickUrl = true;
            var queries = Request.Query.ToDictionary(q => q.Key, q => q.Value);

            var hasCpiQuery = false;
            var cpiUrl = string.Empty;
            var nopId = string.Empty;
            if (queries.Any(t => string.Equals(t.Key, Consts.CpiUrlQuery, StringComparison.InvariantCultureIgnoreCase)))
            {
                // Check if this is a track link for CPI result.
                // Retrieve CPI url & NopID from the query
                hasCpiQuery = true;
                var cpiQuery = queries.FirstOrDefault(t => string.Equals(t.Key, Consts.CpiUrlQuery, StringComparison.InvariantCultureIgnoreCase));
                nopId = queries.FirstOrDefault(t => string.Equals(t.Key, Consts.NopIdQuery, StringComparison.InvariantCultureIgnoreCase)).Value;
                cpiUrl = cpiQuery.Value;
            }

            if (!string.IsNullOrWhiteSpace(clickQuery) && !Regex.IsMatch(clickQuery, ClickLogQueryPattern))
            {
                validClickUrl = false;
                _log.Error("Invalid click query.");
            }

            var backEndUrl = _config.ClickBackendUrl;
            if (string.IsNullOrWhiteSpace(backEndUrl) ||
                string.IsNullOrWhiteSpace(_config.QueryToken) || string.IsNullOrWhiteSpace(_config.HeaderToken))
            {
                validClickUrl = false;
                _log.Error("No backend specified.");
            }

            // Without searchId, the click query is coming form a "Featured" search result (quick link),
            // we cannot track the click on these item.
            if (validClickUrl && clickQuery.Contains("searchId"))
            { 
                TaskHelper.CallScopedAsyncServiceInBackgroundTask<IGstSearchProvider>(async (gstTrackingService) =>
                {
                    await gstTrackingService.ClickTracking(new GstClickTrackingRequest
                    {
                        ClickUrl = clickQuery,
                        Username = nopId
                    });
                });
            }

            if (!hasCpiQuery) return new HttpResponseMessageResult(GetResponseMessage(target));
            
            // If the click tracking has CPI url, we need to do a GET to CPI url & get the actual redirect url
            var cpiUrlRequest = BuildCpiRequestUrl(cpiUrl, _config.QueryToken, _config.HeaderToken,
                _config.Referrer, nopId, _config.CpiUsername, _config.CpiPassword);

            try
            {
                // Perform the CPI request to get the actual url to CPI page.
                var cpiRes = await _requestSender.SendRequest(cpiUrlRequest);

                if (!string.IsNullOrWhiteSpace(cpiRes))
                {
                    // Need to check if response is an uri before redirect user to that uri.
                    return new HttpResponseMessageResult(GetResponseMessage(cpiRes));
                }

                _log.Information($"CPI response is not an url: {cpiRes}");
            }
            catch (UriFormatException ufx)
            {
                _log.Information($"CPI response is not an url: {ufx.Message}");
            }
            catch (Exception ex)
            {
                _log.Error($"Unable to perform CPI request: {cpiUrlRequest.RequestUri} - {ex.Message}");
            }

            // Return empty response (blank page) if cannot redirect to CPI page.
            return new HttpResponseMessageResult(GetResponseMessage(string.Empty));
        }

        private HttpRequestMessage BuildCpiRequestUrl(string cpiUrl, string queryToken, string headerToken, string referrer,
            string nopId, string cpiUsername, string cpiPassword)
        {
            var cpiRequestUrl = new UrlBuilder(cpiUrl);
            var nvParams = cpiRequestUrl.QueryCollection;
            nvParams.Add("token", queryToken);
            nvParams.Add("user", nopId);

            cpiRequestUrl.Query = string.Join("&", nvParams.AllKeys.Select(key => $"{key}={nvParams[key]}"));

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, cpiRequestUrl.ToString());
            requestMessage.Headers.Add("token", headerToken);
            requestMessage.Headers.Add("Referrer", referrer);
            requestMessage.Headers.Add("Authorization", $"Basic {Base64Encode($"{cpiUsername}:{cpiPassword}")}");

            return requestMessage;
        }

        private string Base64Encode(string plainText)
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        /// <summary>
        /// Return Html which executes a redirect from teh client, this helps avoid the 301 code
        /// </summary>
        private static HttpResponseMessage GetResponseMessage(string desUrl)
        {
            HttpResponseMessage response;

            if (string.IsNullOrWhiteSpace(desUrl))
            {
                response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StringContent(string.Empty);
            }
            else
            {
                var content = new StringContent(string.Format(REDIRECT_HTML_FORMAT, desUrl));
                content.Headers.ContentType = new MediaTypeHeaderValue("text/html");

                response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = content;
            }

            return response;
        }
    }
}