using System.Collections.Generic;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Website.Reports.ApiStatus.ViewModel;

public class ApiStatusIndexViewModel
{
    public IList<EricssonApiStatusLog> Logs { get; set; }
}