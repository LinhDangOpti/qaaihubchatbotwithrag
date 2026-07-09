namespace Ericsson.Core.Services.Interfaces.Repository.PlpBoosters
{
    public class PlpBoosterReadModel
    {
        public int ContentId { get; set; }
        public string ContentLanguage { get; set; }
        public bool IsBoosted { get; set; }
        public bool IsOutdated { get; set; }
    }
}