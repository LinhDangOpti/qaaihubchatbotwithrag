namespace Ericsson.Core.Services.Interfaces.Repository.PlpBoosters
{
    public class GetPlpBoosterPaginationInput : PaginationInput
    {
        public bool? IsOutdated { get; set; }
        public bool? IsBoosted { get; set; }
    }
}
