using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models
{
    public class Office
    {
        [Display(Name = "City")]
        public string City { get; set; }

        [Display(Name = "Address line 1")]
        public string AddressLine1 { get; set; }

        [Display(Name = "Address line 2")]
        public string AddressLine2 { get; set; }

        [Display(Name = "Address line 3")]
        public string AddressLine3 { get; set; }

        [Display(Name = "Phone number")]
        public string PhoneNo { get; set; }

        [Display(Name = "Other information line 1")]
        public string OtherInfoLine1 { get; set; }

        [Display(Name = "Other information line 2")]
        public string OtherInfoLine2 { get; set; }
    }
}