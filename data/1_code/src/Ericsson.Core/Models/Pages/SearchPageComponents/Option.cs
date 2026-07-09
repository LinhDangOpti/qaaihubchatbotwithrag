using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.Pages.SearchPageComponents
{
    public class Option
    {
        //Change Label property to LabelText because Label name don't apply help text
        [Display(Name = "Option Label", Description = "Value text is displayed in filter drop-down on frontend.")]
        public string LabelText { get; set; }

        [Display(Name = "Option Value")]
        public string Value { get; set; }

        [Display(Name = "System Id", Description = "Each Id number corresponds to an application in eBiz AllTools API.")]
        public int? SystemId { get; set; }

    }
}
