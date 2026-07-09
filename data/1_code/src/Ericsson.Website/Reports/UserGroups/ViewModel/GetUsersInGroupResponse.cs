using System.Collections.Generic;

namespace Ericsson.Website.Reports.UserGroups.ViewModel;

public class GetUsersInGroupResponse : GraphQueryOption
{
    public IList<Microsoft.Graph.User> Users { get; set; }
}