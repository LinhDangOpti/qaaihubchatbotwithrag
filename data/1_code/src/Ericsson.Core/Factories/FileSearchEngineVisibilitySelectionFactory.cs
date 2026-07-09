using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Define options for search engine visibility dropdown in files (images, office files, pdf...)
    /// </summary>
    public class FileSearchEngineVisibilitySelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<SelectItem>
            {
                new SelectItem { Text = RobotConfiguration.IndexFollow, Value = RobotConfiguration.IndexFollow },
                new SelectItem { Text = RobotConfiguration.NoindexNofollow, Value = RobotConfiguration.NoindexNofollow },
                new SelectItem { Text = RobotConfiguration.IndexNofollow, Value = RobotConfiguration.IndexNofollow },
                new SelectItem { Text = RobotConfiguration.NoindexFollow, Value = RobotConfiguration.NoindexFollow }
            };
        }
    }
}