using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;
using EPiServer.Shell.Security;
using Ericsson.Configuration;
using Ericsson.Core.Schedulers.Base;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Graph.Helpers;
using Microsoft.Graph;

namespace Ericsson.Core.Schedulers.AzureUserGroupsSyncJobs;

[ScheduledPlugIn(DisplayName = "Synchronize user from azure ad to cms - customized", Description =
        "Remove all outdated cms users and groups with azure ad",
    GUID = JobId,
    IntervalType = ScheduledIntervalType.Days, IntervalLength = 1)]
public class AzureUserGroupsSyncJob : EricssonBaseScheduleJobAsync
{
    public const string JobId = "52B8AA73-4E6F-49DB-8880-2B8017D9A701";
    private readonly GraphServiceClient _graphServiceClient;
    private readonly UIRoleProvider _uiRoleProvider;
    private readonly UIUserProvider _uiUserProvider;
    private readonly IWebsiteLogger _logger;

    public AzureUserGroupsSyncJob(IGraphSdkHelper graphSdkHelper, GeneralConfiguration generalConfiguration,
        UIRoleProvider uiRoleProvider, UIUserProvider uiUserProvider, IWebsiteLogger logger)
    {
        _env = generalConfiguration.IsProductionEnvironment ? "Prod" : "Acc";
        _groupNamePrefix = $"{_env}-";
        _newGroupNamePrefix = $"{_env}-Wcm-";
        _uiRoleProvider = uiRoleProvider;
        _uiUserProvider = uiUserProvider;
        _logger = logger;
        JobLogger = CommonLogger.GetLogger(JobId, TimeSpan.FromDays(365));
        _graphServiceClient = graphSdkHelper.GetAuthenticatedClient();
    }

    private readonly string _env;

    private readonly string _groupNamePrefix;
    private readonly string _newGroupNamePrefix;

    protected override async Task<string> ExecuteAsync()
    {
        using var jobMessageScope = new JobMessageScope(OnStatusChanged);

        var groupsFromAd = await GetGroupsFromAd(CancellationToken);
        var errorMessages = new List<string>();

        string GetSummaryOfJobResults(List<JobMessageResult> messageResults)
        {
            var errorRolesResults = messageResults.Where(r => r.Status is JobResultStatus.Error).ToList();
            errorMessages.AddRange(errorRolesResults.Select(r => r.ToString()));

            var successRolesResults = messageResults.Where(r => r.Status is JobResultStatus.Success).ToList();

            var message = new StringBuilder();
            message.AppendLine(
                $" - Total remove: {messageResults.Count} - success: {successRolesResults.Count} - error: {errorRolesResults.Count}");
            foreach (var errorRolesResult in errorRolesResults)
            {
                message.AppendLine($"  - {errorRolesResult.ToString()}");
            }

            return message.ToString();
        }

        var summary = new StringBuilder().AppendLine();

        var removeOutdatedGroups = await RemoveOutdatedGroups(groupsFromAd);
        var removeGroupsSummary = GetSummaryOfJobResults(removeOutdatedGroups);

        summary.AppendLine("Groups:").AppendLine(removeGroupsSummary);

        var removeUsersResult = await RemoveOutdatedUsers(groupsFromAd);
        var removeUsersSummary = GetSummaryOfJobResults(removeUsersResult);

        summary.AppendLine("Users:").AppendLine(removeUsersSummary);

        var message = summary.ToString();
        JobLogger.WriteLog(message);
        ThrowIfErrors(errorMessages, GetDownloadLink());

        return GetSummary();
    }

    /// <summary>
    /// Remove cms groups that have been removed or disabled in azure ad
    /// </summary>
    /// <param name="groupsFromAd"></param>
    /// <returns></returns>
    private async Task<List<JobMessageResult>> RemoveOutdatedGroups(List<Group> groupsFromAd)
    {
        var removeRolesResults = new List<JobMessageResult>();
        var message = $" - Total Groups from Azure: {groupsFromAd.Count}";
        JobMessageScope.OnStatusChanged(message);
        ThrowIfCancellationRequested();

        // select all roles name that exist in azure ad
        var rolesInAd = groupsFromAd.Select(g => g.DisplayName)
            .Select(s =>
                s.Replace(_newGroupNamePrefix, string.Empty).Replace(_groupNamePrefix, string.Empty).ToLowerInvariant())
            .ToList();

        // get all roles in cms database
        var allGroupsInDb = await _uiRoleProvider.GetAllRolesAsync().ToListAsync(CancellationToken);
        // get all roles name exist in cms database
        var rolesInDb = allGroupsInDb.Select(r => r.Name.ToLowerInvariant()).ToList();
        JobMessageScope.OnStatusChanged($" - Total groups in database: {allGroupsInDb.Count}");
        ThrowIfCancellationRequested();

        // find all roles names that exist in cms but has been removed from azure ad groups
        var outdatedRolesInDb = rolesInDb.Except(rolesInAd).ToList();
        JobMessageScope.OnStatusChanged($" - Total outdated roles in database: {outdatedRolesInDb.Count}");
        ThrowIfCancellationRequested();

        if (!outdatedRolesInDb.Any())
        {
            return removeRolesResults;
        }

        JobMessageScope.OnStatusChanged("Start removing outdated roles");
        foreach (var outdatedRole in outdatedRolesInDb)
        {
            var removeRoleResult = new JobMessageResult();
            removeRolesResults.Add(removeRoleResult);
            removeRoleResult.Key = $"Roles: {outdatedRole}";
            try
            {
                var dbResult = await _uiRoleProvider.DeleteRoleAsync(outdatedRole, true);
                removeRoleResult.Status = dbResult ? JobResultStatus.Success : JobResultStatus.Error;
            }
            catch (Exception e)
            {
                removeRoleResult.Message = e.Message;
                removeRoleResult.Status = JobResultStatus.Error;
                _logger.Error(e, $"remove group {outdatedRole} error");
                JobMessageScope.OnStatusChanged($"remove group {outdatedRole} error: {e.Message}");
            }
        }

        return removeRolesResults;
    }

    /// <summary>
    /// Remove cms users that have been removed from azure ad
    /// </summary>
    /// <param name="groupsFromAd">all groups and users information from azure ad</param>
    /// <returns></returns>
    private async Task<List<JobMessageResult>> RemoveOutdatedUsers(List<Group> groupsFromAd)
    {
        var removeUserResults = new List<JobMessageResult>();
        
        // extract all distinct users from ad groups
        var allUsersInAd = groupsFromAd.Where(g => g.Members?.Any() == true).SelectMany(g => g.Members)
            .OfType<User>()
            .DistinctBy(u => u.Id).ToList();
        
        // get distinct users signum equivalent to MailNickName in azure ad
        var userNamesInAd = allUsersInAd
            .Where(u => !string.IsNullOrWhiteSpace(u.MailNickname)).Select(u => u.MailNickname.ToLowerInvariant())
            .ToList();
        JobMessageScope.OnStatusChanged($"Total user in azure: {allUsersInAd.Count}");
        ThrowIfCancellationRequested();

        // get all users signnum (user name) in cms data base
        var allUsersInDb = await _uiUserProvider.GetAllUsersAsync(0, int.MaxValue)
            .Select(u => u.Username.ToLowerInvariant()).ToListAsync();
        JobMessageScope.OnStatusChanged($"Total users in database: {allUsersInDb.Count}");
        ThrowIfCancellationRequested();

        // find all users that exist in database but not in azure ad
        var outdatedUsersInDb = allUsersInDb.Except(userNamesInAd).ToList();

        if (!outdatedUsersInDb.Any())
        {
            return removeUserResults;
        }

        JobMessageScope.OnStatusChanged("Start removing outdated users");
        foreach (var outdatedUser in outdatedUsersInDb)
        {
            var result = new JobMessageResult
            {
                Key = $"User: {outdatedUser}",
            };
            removeUserResults.Add(result);
            try
            {
                var removeResult = await _uiUserProvider.DeleteUserAsync(outdatedUser, true);
                result.Status = removeResult ? JobResultStatus.Success : JobResultStatus.Error;
            }
            catch (Exception e)
            {
                result.Status = JobResultStatus.Error;
                result.Message = e.Message;
                _logger.Error(e, $"remove user {outdatedUser} error");
                JobMessageScope.OnStatusChanged($"remove user {outdatedUser} error: {e.Message}");
            }
        }

        return removeUserResults;
    }


    /// <summary>
    /// Call graph api to get all groups including members in azure ad
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private async Task<List<Group>> GetGroupsFromAd(CancellationToken cancellationToken)
    {
        var groups = new List<Group>();
        try
        {
            var request = _graphServiceClient.Groups.Request();

            // due to different env, display name of group, 'acc-' prefix is user for lower env, and 'prod-' use for production
            var groupsRequest = request
                .Filter($"startsWith(displayName, '{_groupNamePrefix}')")
                .Select(x => new
                {
                    x.Id,
                    x.DisplayName
                })
                // need to expand users member then we can get all users in existing groups
                .Expand("members($select=id,mail,mailNickname)");
            // due to graph only support 100 items per request, we need to do a loop to fetch all users and groups
            while (groupsRequest != null)
            {
                var result = await groupsRequest.GetAsync(cancellationToken);
                groups.AddRange(result.CurrentPage);
                groupsRequest = result.NextPageRequest;
            }

            return groups;
        }
        catch (Exception e)
        {
            _logger.Error(e, "Get user from azure error");
            throw;
        }
    }
}