using EPiServer.Cms.UI.AspNetIdentity;
using EPiServer.Data.Dynamic;
using EPiServer.Logging;
using EPiServer.PlugIn;
using EPiServer.ServiceLocation;
using EPiServer.Shell.Security;
using Ericsson.Core.Schedulers.RemoveOldUsers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ericsson.Core.Schedulers.Base;

namespace Ericsson.Core.Schedulers.RemoveOldUsers
{
    [ScheduledPlugIn(DisplayName = "Remove old user of last login user - customized",
        GUID = JobId,
        Description = "Remove all users of last login user plugin who didn't login for special time")]
    public class RemoveOldLogInUserJob : EricssonBaseScheduleJob
    {
        public const string JobId = "62C0C93C-1D1C-4842-A3AA-5582F0C27F5E";
        private readonly List<string> _errorMessages = new();
        private readonly UIUserProvider _uIUserProvider;
        private readonly ILogger _logger = LogManager.GetLogger(typeof(RemoveOldLogInUserJob));
        private readonly ServiceAccessor<ApplicationUserManager<ApplicationUser>> _userManager;

        public RemoveOldLogInUserJob(UIUserProvider uIUserProvider, ServiceAccessor<ApplicationUserManager<ApplicationUser>> userManager)
        {
            _uIUserProvider = uIUserProvider;
            _userManager = userManager;
        }

        protected override string ExecuteInternal()
        {
            var storeSetting = typeof(LastLoginUserSettingStore).GetOrCreateStore();
            var settings = storeSetting.LoadAll<LastLoginUserSettingStore>().FirstOrDefault();
            ThrowIfCancellationRequested();
            if (settings == null)
            {
                throw new Exception("No settings found, Please config setting at /LastLoggedInUsers/Settings");
            }

            var maxDayIntervalFromNow = settings.MaxDaysIntervalFromNow;
            var endTime = DateTime.Now;
            var oldDate = endTime.AddDays(-maxDayIntervalFromNow);
            ThrowIfCancellationRequested();
            var removeResult = RemoveUserBeforeAsync(oldDate).Result;
            ThrowIfErrors(_errorMessages);
            SummaryMessage.Insert(0, $"Total remove users {removeResult.Count} before {oldDate}<br>");

            SummaryMessage.AppendLine($"{string.Join(", ", removeResult)}");

            return SummaryMessage.ToString();
        }

        private async Task<List<string>> RemoveUserBeforeAsync(DateTime removeBefore)
        {
            ThrowIfCancellationRequested();

            var removeUsers =  GetUsersAsync(removeBefore);
            ThrowIfCancellationRequested();
            if (removeUsers?.Any() != true)
            {
                OnMessageChanged($"No users found", true);
                return [];
            }

            OnMessageChanged($"Start remove users before {removeBefore} ");
            OnMessageChanged($"remove users list {string.Join(", ", removeUsers)}", true);

            ThrowIfCancellationRequested();
            var message = await RemoveUsersAsync(removeUsers);
            if (!string.IsNullOrWhiteSpace(message))
            {
                _errorMessages.Add(message);
            }
            return removeUsers;
        }

        private async Task<string> RemoveUsersAsync(List<string> removeUsers)
        {
            try
            {
                foreach (var username in removeUsers)
                {
                    await _uIUserProvider.DeleteUserAsync(username, true);
                }

                return string.Empty;
            }
            catch (Exception e)
            {
                _logger.Error("remove users async with filter fail", e);
                return e.Message;
            }
        }

        /// <summary>
        /// GetUsersAsync
        /// </summary>
        /// <param name="removeBefore"></param>
        /// <returns></returns>
        private List<string> GetUsersAsync(DateTime removeBefore)
        {
            try
            {
                var userManager = _userManager();
                var existingUsers = userManager.Users.Where(m => m.LastLoginDate <= removeBefore).Select(m => m.UserName).ToList();
                return existingUsers;
            }
            catch (Exception e)
            {
                _logger.Error("Get users async with filter fail", e);
                return null;
            }
        }
    }
}