using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Plugins.CleanupQbankMedia.Models;
public class MediaRequestModel
{
    public IEnumerable<int> SelectedIds { get; set; }

    public MediaRequestModel()
    {
        SelectedIds = Enumerable.Empty<int>();
    }
}