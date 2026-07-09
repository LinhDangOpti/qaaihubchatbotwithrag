namespace Ericsson.Website.Plugins.PlpSearchBoosters.Controllers.Models
{
    public class PlpBoosterViewModel
    {
        public int ContentId { get; set; }
        public string ContentLanguage { get; set; }
        public string ContentName { get; set; }
        public bool IsBoosted { get; set; }
        public bool IsOutdated { get; set; }
        public string EditUrl { get; set; }
        public string PublicUrl { get; set; }
    }
}