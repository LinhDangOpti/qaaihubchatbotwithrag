using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Newtonsoft.Json;
using Qbank.Connector.Core.Web;
using Qbank.Connector.EpiCore.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Models.Interfaces;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Pages.Abstractions
{
    /// <summary>
    /// All pages that can be a shown list on current site
    /// </summary>
    public abstract class ListablePage : PublicContentPage, IHasListImage
    {
        #region Content tab

        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [GroupingHeader("Listing section")]
        [CultureSpecific]
        [Display(Name = "Listing heading", Order = 310, GroupName = TabGroupNames.Content, Description = "Short alternative heading for listings.")]
        public virtual string ListHeading
        {
            get
            {
                var heading = this.GetPropertyValue(p => p.ListHeading);

                if (!string.IsNullOrWhiteSpace(heading))
                    return heading;
                else
                {
                    return !string.IsNullOrWhiteSpace(Heading) ? Heading : Name;
                }
            }
            set { this.SetPropertyValue(p => p.ListHeading, value); }
        }

        [CultureSpecific]
        [JsonIgnore]
        [Display(Name = "Listing image", Order = 320, GroupName = TabGroupNames.Content, Description = "Displays in listing instead of default image container.")]
        [UIHint(UIHint.QBankMedia)]
        [UISetting(false)]
        public virtual ContentReference ListImage { get; set; }

        [GroupingFooter]
        [UIHint(MediumTextBoxEditorDescriptor.MediumTextBox)]
        [CultureSpecific]
        [StringLength(500)]
        [Display(Order = 321, GroupName = TabGroupNames.Content)]
        public virtual string ListImageAltText { get; set; }
        #endregion
    }
}