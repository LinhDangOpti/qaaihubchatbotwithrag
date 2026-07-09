using EPiServer.Personalization.VisitorGroups;
using Ericsson.Core.Factories;

namespace Ericsson.Core.Business.VisitorGroups
{
    /// <summary>
    /// Model for Account details visitor group
    /// </summary>
    [EPiServer.Data.Dynamic.EPiServerDataStore(AutomaticallyRemapStore = true)]
    public class PortalBasedVisitorGroupCriteriaModel : CriterionModelBase
    {
        #region Editable Properties

        /// <summary>
        /// Name of the account details property that we will check value against.
        /// </summary>
        [CriterionPropertyEditor(SelectionFactoryType = typeof(UserSearchTypeSelectionFactory))]
        public string UserSearchType { get; set; }

        /// <summary>
        /// Equals/Not Equals/Starts With, etc.
        /// </summary>
        [CriterionPropertyEditor(SelectionFactoryType = typeof(FilterConditionSelectionFactory))]
        public string Condition { get; set; }

        /// <summary>
        // This property is set by admin/editor and will be compared with the appropriate account details property we get from user claims.
        /// </summary>
        [CriterionPropertyEditor]
        public string AccountValue { get; set; }
        #endregion

        public override ICriterionModel Copy()
        {
            return ShallowCopy();
        }
    }
}
