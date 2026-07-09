#nullable enable
using EPiServer.Data.Dynamic;
using EPiServer.Shell.Security;
using Ericsson.Core;
using Ericsson.Core.Schedulers.RemoveOldUsers.Models;
using Ericsson.Website.Reports.LastLoggedInUsers.ViewModels;
using Ericsson.Website.Reports.LastLoggedInUsers.Models.Apis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Website.Reports.LastLoggedInUsers
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
    [Route("api/last-login-user")]
    [ApiController]
    public class LastLoggedInUsersApiController(UIUserProvider uIUserProvider) : Controller
    {
        [Route("remove-users")]
        [HttpPost]
        public async Task<ActionResult> RemoveUsersAsync([FromBody] string[] removeUserNames)
        {
            if (removeUserNames?.Any() != true)
            {
                return Error("Invalid UserNames, can't be empty or null");
            }

            foreach (var t in removeUserNames)
            {
                try
                {
                    await uIUserProvider.DeleteUserAsync(t, true);
                }
                catch (Exception e)
                {
                    return Error(e.Message);
                }
            }
            return Success(new RemoveUserResponse { Total = removeUserNames.Length });
        }

        [Authorize(Roles = Global.CmsRole.AuthorizedAdmin)]
        [Route("settings")]
        [HttpPost]
        public ActionResult Settings(LastLoginSetting setting)
        {
            if (!ModelState.IsValid)
            {
                return Error(data: ModelState);
            }

            var store = typeof(LastLoginUserSettingStore).GetOrCreateStore();
            var existingData = store.LoadAll<LastLoginUserSettingStore>().FirstOrDefault();
            var updateSettings = LastLoginSetting.ToStore(setting);
            if (existingData != null)
            {
                updateSettings.Id = existingData.Id;
            }

            store.Save(updateSettings);

            return Success(updateSettings);
        }

        private ActionResult Success<T>(T result)
        {
            return Ok(BaseApiResponse<T>.Success(result));
        }

        private ActionResult Error<T>(string? message = null, T? data = default)
        {
            return Ok(BaseApiResponse<object>.Error(message));
        }

        private ActionResult Error(string message)
        {
            return Ok(BaseApiResponse<object>.Error(message));
        }

    }
}