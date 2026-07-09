using System.ComponentModel.DataAnnotations;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    /// <summary>
    /// Press release subscription form view model
    /// This view model is only used to validate data from client
    /// </summary>
    public class PressReleaseSubscriptionFormBlockViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Company { get; set; }

        public bool RegulatoryPRs { get; set; }
    }
}