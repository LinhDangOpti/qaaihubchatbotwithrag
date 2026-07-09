using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// provide collection for search engine visibility control that is used in public pages
    /// </summary>
    public class SearchEngineVisibilitySelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var defaultItem = new SelectItem { Text = RobotConfiguration.IndexFollow, Value = RobotConfiguration.IndexFollow };
            if (metadata != null)
                metadata.InitialValue = defaultItem;

            return new List<SelectItem>
            {
                defaultItem,
                new SelectItem {Text = RobotConfiguration.NoindexNofollow, Value = RobotConfiguration.NoindexNofollow},
                new SelectItem {Text = RobotConfiguration.IndexNofollow, Value = RobotConfiguration.IndexNofollow},
                new SelectItem {Text = RobotConfiguration.NoindexFollow, Value = RobotConfiguration.NoindexFollow}
            };
        }
    }
}