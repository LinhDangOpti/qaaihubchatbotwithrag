using Microsoft.Graph;
using System.Collections.Generic;

namespace Ericsson.Website.Reports.UserGroups.ViewModel;

public class GetGroupResponse : GraphQueryOption
{
    public IList<Group> Groups { get; set; }
}

public class GraphQueryOption
{
    public string SkipToken { get; set; }

    public string Filter { get; set; }

    public long? TotalRecord { get; set; }

    public long PageSize { get; set; }

    public int CurrentPage { get; set; }
}