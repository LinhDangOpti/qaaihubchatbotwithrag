namespace Ericsson.Core.Models.Entities
{
    public class PrioritizedLandingPage
    {
        public int ContentId { get; set; }
        public string ContentLanguage { get; set; }
        public bool IsBoosted { get; set; }
        public bool IsOutdated { get; set; }
    }
}