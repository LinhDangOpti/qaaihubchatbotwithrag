using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.ClientTypes;
using Ericsson.Core.WebApi.Interfaces;
using Ericsson.Website.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using Ericsson.Core.Business;

namespace Ericsson.Website.WebApi.Controllers
{
    /// <summary>
    /// This API controller host a special action that need to write a value to a session cookie to make the value accessible to client JS.
    /// </summary>
    /// <seealso cref="Ericsson.Website.WebApi.Controllers.BaseApiController" />
    [Authorize(Roles = "Authenticated")]
    public class SessionRequiredAccountController : BaseApiController
    {
        private readonly EbusinessConfiguration _ebizConfiguration;

        public SessionRequiredAccountController(EbusinessConfiguration ebizConfiguration)
        {
            _ebizConfiguration = ebizConfiguration;
        }

        [Route("api/session/portal/extranetUpdateEcdNopId")]
        [HttpGet]
        public object UpdateEcdNopId(string nopId)
        {
            var userName = BusinessPortalApiHelper.EncryptForUri(User.Identity.Name, _ebizConfiguration.EncryptionKey);
            var encryptedNopId = BusinessPortalApiHelper.EncryptForUri(nopId, _ebizConfiguration.EncryptionKey);
            Request.Cookies.TryGetValue(Global.WebApiConstants.UpdateNopIdCookieName, out var updatedNopId);

            if (updatedNopId != nopId)
            {
                _ = UpdateNopIdAsync(userName, nopId, updatedNopId, encryptedNopId);
                // After updating nopId, set the cookie value to indicate the updated value so that client JS can access it.
                Response.Cookies.Append(Global.WebApiConstants.UpdateNopIdCookieName, nopId);
            }

            return new PortalDataApiModel<object>
            {
                Result = true
            };
        }

        private async Task UpdateNopIdAsync(string userName, string nopId, string updatedNopId, string encryptedNopId)
        {
            IWebsiteLogger websiteLogger = ServiceLocator.Current.GetRequiredService<IWebsiteLogger>();
            websiteLogger.Information($"Update NopId from '{nopId}' to '{updatedNopId}' in background.");

            try
            {
                var ecdProfileApiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.EcdUserProfile);
                ecdProfileApiConfig.RequestUri = string.Format(ecdProfileApiConfig.BaseAddress, userName);
                var apiConfig = BusinessPortalApiHelper.GetApiConfiguration(ApiServices.UpdateEcdNopId);
                apiConfig.RequestUri = string.Format(apiConfig.BaseAddress, encryptedNopId, userName);

                var httpClientHelper = ServiceLocator.Current.GetRequiredService<IHttpClientHelper<Ebiz>>();
                await httpClientHelper.Get<object>(apiConfig);
            }
            catch (Exception e)
            {
                var message = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
                websiteLogger.Error($"Falied to update ECD NOP ID: {nopId}. Message: {message}");
            }
        }
    }
}