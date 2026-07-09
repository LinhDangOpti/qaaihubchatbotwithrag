using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Plugins.CleanFilesUploadedViaForms.Models;

public class CleanupMediasRequestModel
{
    public IEnumerable<int> SelectedIds { get; set; }

    public CleanupMediasRequestModel()
    {
        SelectedIds = Enumerable.Empty<int>();
    }
}