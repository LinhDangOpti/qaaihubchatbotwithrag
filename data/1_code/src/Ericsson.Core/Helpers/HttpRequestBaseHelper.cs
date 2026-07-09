using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Helpers
{
    public static class HttpRequestBaseHelper
    {
        /// <summary>
        /// Firstly, attempt to get the country from CF header, then fallback to Akamai header. This method never returns null. It will return string.Empty if the header is missing.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetCountryFromHeader(this HttpRequest request)
        {
            return request.Headers["ip-country-fixed"].Fallback(request.Headers["Country"]).ToString();
        }

        public static Uri GetUri(this HttpRequest request)
        {
            if (request == null)
                return null;
            return new Uri(request.GetDisplayUrl());
        }

        public static string GetVideoEntryFromQueryParameters(this HttpRequest request)
        {
            if (request == null)
            {
                return null;
            }

            return request.Query[Global.VideoDialogConstants.QueryParamName];
        }

        /// <summary>
        /// Get file size from http
        /// </summary>
        /// <param name="uriPath"></param>
        /// <returns></returns>
        public static async Task<long?> GetTotalBytes(Uri uriPath)
        {
            var httpClientFactory = ServiceLocator.Current.GetInstance<IHttpClientFactory>();
            var logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            try
            {
                using var client = httpClientFactory.CreateClient(Global.GlobalHttpClientName);
                
                HttpRequestMessage message = new HttpRequestMessage(HttpMethod.Head, uriPath);

                using var response = await client.SendAsync(message);
                
                response.EnsureSuccessStatusCode();
                
                return response.Content.Headers.ContentLength;
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Unable to get content length of ${uriPath}");
            }

            return null;
        }

        public static bool IsXhrRequest(this HttpRequest request)
        {
            var query = request.Query;
            if (query[Global.ResponseHeaders.XRequestedWith] == "XMLHttpRequest")
            {
                return true;
            }

            var headers = request.Headers;
            return headers[Global.ResponseHeaders.XRequestedWith] == "XMLHttpRequest";
        }
    }
}