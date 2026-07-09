using EPiServer.Personalization.VisitorGroups;
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Business.VisitorGroups.LimitedTime;

[EPiServer.Data.Dynamic.EPiServerDataStore(AutomaticallyRemapStore = true)]
public class LimitedTimeVisitorGroupCriteriaModel :  CriterionModelBase
{
    [Required]
    [CriterionPropertyEditor(LabelTranslationKey = "/visitorgroup/criteria/limited_time/QueryParamName")]
    public string QueryParamName { get; set; }

    [Required]
    [CriterionPropertyEditor(LabelTranslationKey = "/visitorgroup/criteria/limited_time/NumberOfDays")]
    public int NumberOfDays { get; set; }

    public override ICriterionModel Copy()
    {
        return ShallowCopy();
    }
}