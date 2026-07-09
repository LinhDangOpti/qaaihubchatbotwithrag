using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Plugins.FileIndexSettingManager.Models
{
    public class UpdateFileIndexValueRequestModel
    {
        public string NewIndexValue { get; set; }
        public IEnumerable<int> AffectedFileIds { get; set; }
        public string UpdatedBy { get; set; }

        public UpdateFileIndexValueRequestModel()
        {
            AffectedFileIds = Enumerable.Empty<int>();
        }
    }
}