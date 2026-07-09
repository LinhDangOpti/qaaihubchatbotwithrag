using EPiServer.Personalization.VisitorGroups;
using Ericsson.Core.Factories;

namespace Ericsson.Core.Models.Dds.VisitorGroups
{
    /// <summary>
    /// Market criterion model used in Personalization.
    /// </summary>
    /// <seealso cref="EPiServer.Personalization.VisitorGroups.CriterionModelBase" />
    public class MarketModel : CriterionModelBase
    {
        [CriterionPropertyEditor(SelectionFactoryType = typeof(MarketSelectionFactory), LabelTranslationKey = "/visitorgroup/criteria/market/marketid")]
        public string MarketId { get; set; }

        public override ICriterionModel Copy()
        {
            return ShallowCopy();
        }
    }
}