#nullable enable
using System.ComponentModel.DataAnnotations;

namespace Ericsson.Website.WebApi.Controllers.AccountControllers
{
    public class SetAccountInfoRequestModel
    {
        public string? NopId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid portal account id")]
        public int AccountId { get; set; }
        public string? PortalAccountName { get; set; }
        public string? ProductManuals { get; set; }
    }
}