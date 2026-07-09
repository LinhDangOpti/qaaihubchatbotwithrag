using EPiServer.Personalization.VisitorGroups;
using Ericsson.Core.Factories;

namespace Ericsson.Core.Business.VisitorGroups.ExtranetApplication;

public class ExtranetApplicationCriterionModel : CriterionModelBase
{
    [CriterionPropertyEditor(SelectionFactoryType = typeof(ExtranetApplicationSelectionFactory),
        LabelTranslationKey = "/visitorgroup/criteria/extranetApplication/systemId")]
    public string SystemId { get; set; }
    
    public override ICriterionModel Copy()
    {
        return ShallowCopy();
    }
}