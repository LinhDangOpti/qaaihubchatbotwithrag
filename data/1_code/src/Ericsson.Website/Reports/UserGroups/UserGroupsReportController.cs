using EPiServer.Framework.Cache;
using Ericsson.Configuration;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.WebApi.Graph.Helpers;
using Ericsson.Website.Reports.UserGroups.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Group = Microsoft.Graph.Group;
using User = Microsoft.Graph.User;

namespace Ericsson.Website.Reports.UserGroups;

[Authorize(Roles = "Administrators")]
[Route("[controller]/[action]")]
public class UserGroupsReportController : Controller
{
    private readonly GraphServiceClient _graphServiceClient;
    private readonly IWebsiteLogger _logger;
    private readonly GeneralConfiguration _generalConfiguration;
    private readonly IWebsiteCache _websiteCache;
    private const int PageSize = 20;
    private const int MaxIdmPageSize = 100;
    private const string GroupCacheKey = "_groups_idm_cache_key";

    private static string[] _groupPagingToken = new string[100];
    private static string[] _memberPagingToken = new string[100];
    private static string[] _groupsOfUserPagingToken = new string[100];
    private readonly TimeSpan _cacheGroupsTime = TimeSpan.FromMinutes(5);

    public UserGroupsReportController(IGraphSdkHelper graphSdkHelper,
        IWebsiteLogger logger,
        GeneralConfiguration generalConfiguration, ICachingProviderFactory cachingProviderFactory)
    {
        _graphServiceClient = graphSdkHelper.GetAuthenticatedClient();
        _logger = logger;
        _generalConfiguration = generalConfiguration;
        _websiteCache = cachingProviderFactory.Create(true);
    }

    [Route("/reports/user-groups")]
    public IActionResult Index()
    {
        return View("~/Reports/UserGroups/Views/Index.cshtml");
    }

    public async Task<JsonResult> GetGroups(string skipToken, string query, int pageNo)
    {
        var groupList = await GetOrCreateGroupsAsync();
        var allQueryResults = MergeGroup(groupList);
        if (!string.IsNullOrWhiteSpace(query))
        {
            allQueryResults = allQueryResults
                .Where(grouping => grouping.Key?.Contains(query, StringComparison.InvariantCultureIgnoreCase) == true);
        }

        allQueryResults = allQueryResults.Where(grouping => grouping.Any());

        var queryResults = allQueryResults.ToList();
        var groups = queryResults.Select(g => g.First()).Skip(pageNo * PageSize).Take(PageSize);
        var response = new GetGroupResponse
        {
            Groups = groups.ToList(),
            CurrentPage = pageNo,
            TotalRecord = queryResults.Count,
            Filter = query,
            PageSize = PageSize
        };

        return Json(response);
    }

    public async Task<JsonResult> GetUsersInGroup(string groupId, string skipToken, int pageNo, string searchQuery)
    {
        var response = new GetUsersInGroupResponse
        {
            Users = new List<User>(),
            CurrentPage = pageNo,
            PageSize = PageSize,
            Filter = searchQuery
        };

        if (string.IsNullOrEmpty(groupId))
            return Json(response);

        var groups = await GetOrCreateGroupsAsync();
        var currentGroup =
            groups.FirstOrDefault(g => g.Id.Equals(groupId, StringComparison.InvariantCultureIgnoreCase));
        if (currentGroup == null)
        {
            return Json(response);
        }

        var sameGroupNameIds = groups.Where(g =>
                g.DisplayName.Equals(currentGroup.DisplayName, StringComparison.InvariantCultureIgnoreCase))
            .Select(g => g.Id).ToList();

        var usersInGroups = (await Task.WhenAll(sameGroupNameIds.Select(QueryAllUsersInGroupAsync))).SelectMany(m => m).DistinctBy(m => m.Id)
;
        if (!string.IsNullOrEmpty(searchQuery))
        {
            usersInGroups = usersInGroups.Where(u =>
                u.DisplayName.Contains(searchQuery, StringComparison.InvariantCultureIgnoreCase));
        }

        var totalQueriesUsers = usersInGroups.OrderBy(m => m.DisplayName).ToList();
        response.Users = totalQueriesUsers.Skip(pageNo * PageSize).Take(PageSize).ToList();
        response.TotalRecord = totalQueriesUsers.Count;
        return Json(response);
    }

    public async Task<JsonResult> GetGroupsOfUser(string userId, string skipToken, int pageNo)
    {
        var response = new GetGroupResponse
        {
            Groups = new List<Group>(),
            CurrentPage = pageNo,
        };

        if (string.IsNullOrEmpty(userId))
            return Json(response);

        //query
        var queryOptions = new List<QueryOption>
        {
            new("$count", "true"),
            new("$select", "id,displayName,description")
        };

        //handle user click previous page button
        if (pageNo > 0)
        {
            skipToken = _groupsOfUserPagingToken[pageNo];
        }
        else
        {
            //reset paging token
            _groupsOfUserPagingToken = new string[100];
        }

        if (!string.IsNullOrEmpty(skipToken) && pageNo > 0)
        {
            queryOptions.Add(new QueryOption("$skiptoken", skipToken));
        }

        var request = _graphServiceClient.Users[userId].MemberOf.Request(queryOptions);

        //Add ConsistencyLevel=Eventual to header to get total record from GraphAPI
        request.Headers.Add(new HeaderOption("ConsistencyLevel", "Eventual"));

        try
        {
            var result = await request
                .Top(PageSize)
                .Filter(GetFilter())
                .GetAsync();

            response.TotalRecord = GetODataCount(result.AdditionalData);

            if (result is { Count: > 0 })
            {
                foreach (var item in result.CurrentPage)
                {
                    response.Groups.Add((Group)item);
                }

                if (result.NextPageRequest != null)
                {
                    var skipTokenQueryOption = result.NextPageRequest.QueryOptions
                        .FirstOrDefault(qo => qo.Name == "$skiptoken");

                    if (skipTokenQueryOption != null)
                    {
                        response.SkipToken = skipTokenQueryOption.Value;
                        _groupsOfUserPagingToken[pageNo + 1] = skipTokenQueryOption.Value;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Unable to get groups of user {userId} via Graph API");
        }

        return Json(response);
    }

    public async Task<JsonResult> GetTotalUsers()
    {
        var response = new GetUsersInGroupResponse
        {
            Users = new List<User>()
        };

        //query
        var queryOptions = new List<QueryOption>
        {
            new("$expand", "members($select=id)")
        };

        var request = _graphServiceClient.Groups.Request(queryOptions);

        try
        {
            var result = await request
                .Filter(GetFilter())
                .Select(x => new
                {
                    x.Id,
                })
                .GetAsync();

            while (true)
            {
                if (result is { Count: > 0 })
                {
                    foreach (var group in result.CurrentPage)
                    {
                        if (group.Members is { Count: > 0 })
                            response.Users.AddRange(group.Members.CurrentPage.Cast<User>());
                    }
                }

                if (result.NextPageRequest == null)
                    break;

                result = await result.NextPageRequest.GetAsync();
            }

            //remove duplication user id in list
            response.TotalRecord = response.Users.DistinctBy(i => i.Id).Count();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Unable to get total users via Graph API");
        }

        return Json(new GetUsersInGroupResponse { TotalRecord = response.TotalRecord });
    }

    public async Task<JsonResult> GetTotalGroups()
    {
        var groups = await GetOrCreateGroupsAsync();

        var response = new GetGroupResponse()
        {
            TotalRecord = MergeGroup(groups).Count()
        };


        return Json(response);
    }

    #region private

    private IEnumerable<IGrouping<string, Group>> MergeGroup(IList<Group> groups)
    {
        return groups.GroupBy(g => g.DisplayName.ToLowerInvariant());
    }

    private async Task<IList<User>> QueryAllUsersInGroupAsync(string groupId)
    {
        //query
        var queryOptions = new List<QueryOption>
        {
            new("$count", "true"),
            new("$select", "id,displayName,jobTitle,mail")
        };

        var requestUrl = _graphServiceClient.Groups[groupId].Members.AppendSegmentToRequestUrl("microsoft.graph.user");

        var request = new GroupMembersCollectionWithReferencesRequestBuilder(requestUrl, _graphServiceClient).Request(queryOptions);

        //Add ConsistencyLevel=Eventual to header to get total record from GraphAPI
        request.Headers.Add(new HeaderOption("ConsistencyLevel", "Eventual"));
        var users = new List<User>();
        var userRequest = request
            .Top(MaxIdmPageSize);
        try
        {
            while (userRequest != null)
            {
                var result = await userRequest
                    .GetAsync();
                userRequest = result.NextPageRequest;
                users.AddRange(result.CurrentPage.ToUserList());
            }

        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Unable to get user in group {groupId} via Graph API");
            return new List<User>();
        }

        return users;
    }
    private async Task<IList<Group>> GetOrCreateGroupsAsync()
    {
        if (_websiteCache.TryGet<IList<Group>>(GroupCacheKey, out var cache))
        {
            return cache;
        }
        var allGroups = await GetAllGroupsAsync();
        Func<Group, bool> filterEricGr = _generalConfiguration.IsProductionEnvironment
            ? group => group.DisplayName.StartsWith("Prod")
            : group => group.DisplayName.StartsWith("Acc");
        var groupsOrderByName = allGroups.Where(filterEricGr).OrderBy(m => m.DisplayName).ToList();
        _websiteCache.Insert(GroupCacheKey, groupsOrderByName,
            new CacheEvictionPolicy(_cacheGroupsTime, CacheTimeoutType.Absolute));

        return groupsOrderByName;
    }

    private void ExpiredGroupsCache()
    {
        _websiteCache.Remove(GroupCacheKey);
    }

    private IList<QueryOption> BuildQueries(string skipToken = null, string query = null, string? expanded = null, string? orderBy = null)
    {

        //query
        var queryOptions = new List<QueryOption>
        {
            new("$count", "true"),
        };
        if (!string.IsNullOrEmpty(skipToken))
        {
            queryOptions.Add(new QueryOption("$skiptoken", skipToken));
        }

        if (!string.IsNullOrEmpty(query))
        {
            queryOptions.Add(new QueryOption("$search", $"\"displayName:{query}\""));
        }

        if (!string.IsNullOrWhiteSpace(expanded))
        {
            queryOptions.Add(new("$expand", expanded));
        }

        if (!string.IsNullOrWhiteSpace(orderBy))
        {
            queryOptions.Add(new QueryOption("$orderby", orderBy));
        }

        return queryOptions;
    }

    private async Task<IList<Group>> GetAllGroupsAsync()
    {
        var groups = new List<Group>();
        var queryOptions = BuildQueries();
        var request = _graphServiceClient.Groups.Request(queryOptions);

        //Add ConsistencyLevel=Eventual to header to get total record from GraphAPI
        request.Headers.Add(new HeaderOption("ConsistencyLevel", "Eventual"));
        try
        {
            var groupsRequest = request
                .Top(MaxIdmPageSize)
                .Filter(GetFilter())
                .Select(x => new
                {
                    x.Id,
                    x.DisplayName,
                    x.Description,
                });
            while (groupsRequest != null)
            {
                var result = await groupsRequest.GetAsync();
                groups.AddRange(result.CurrentPage);
                groupsRequest = result.NextPageRequest;
            }

            return groups;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Unable to get groups via Graph API");
            return new List<Group>();
        }

    }

    private async Task<long> CountTotalGroupsAsync()
    {
        var queryOptions = new List<QueryOption>
        {
            new("$count", "true"),
        };
        var request = _graphServiceClient.Groups.Request(queryOptions);

        //Add ConsistencyLevel=Eventual to header to get total record from GraphAPI
        request.Headers.Add(new HeaderOption("ConsistencyLevel", "Eventual"));
        try
        {
            var result = await request
                .Top(1)
                .Filter(GetFilter())
                .Select(x => new
                {
                    x.Id,
                })
                .GetAsync();

            if (result is { Count: > 0 })
            {
                return GetODataCount(result.AdditionalData) ?? 0;
            }
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Unable to get total groups via Graph API");
        }

        return -1;

    }

    private long? GetODataCount(IDictionary<string, object> additionalData)
    {
        if (additionalData == null)
        {
            return null;
        }

        return additionalData.TryGetValue("@odata.count", out var dataCount)
            ? (long?)JsonConvert.DeserializeObject<dynamic>(dataCount.ToString())
            : null;
    }

    private string GetFilter()
    {
        return _generalConfiguration.IsProductionEnvironment
            ? "startsWith(displayName, 'Prod-Wcm-')"
            : "startsWith(displayName, 'Acc-Wcm-')";
    }

    #endregion
}