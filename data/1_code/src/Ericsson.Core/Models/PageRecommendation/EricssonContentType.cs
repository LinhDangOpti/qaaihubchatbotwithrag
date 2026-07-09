using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using System.ComponentModel.DataAnnotations;
namespace Ericsson.Core.Models.PageRecommendation
{
    public class EricssonContentType
    {
        [SelectOne(SelectionFactoryType = typeof(ContentTypeSelectionFactory))]
        [Display(Name = "Selected Content Type")]
        public virtual int SelectedContentType { get; set; }
    }
}