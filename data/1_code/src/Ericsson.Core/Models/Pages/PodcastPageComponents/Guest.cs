using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using Qbank.Connector.EpiCore.DataAnnotations;
using Qbank.Connector.Core.Web;

namespace Ericsson.Core.Models.Pages.PodcastPageComponents
{
    public class Guest
    {
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name should not be empty")]
        public string GuestName { get; set; }

        [Display(Name = "Title")]
        public string Title { get; set; }

        [UIHint(UIHint.QBankMedia)]
        [UISetting(false)]
        [Display(Name = "Avatar")]
        public ContentReference Avatar { get; set; }
    }
}