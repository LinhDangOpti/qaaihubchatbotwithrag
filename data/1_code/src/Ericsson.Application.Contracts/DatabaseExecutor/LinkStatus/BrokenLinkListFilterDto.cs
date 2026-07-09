using Ericsson.Application.Contracts.Dtos;

namespace Ericsson.Application.Contracts.DatabaseExecutor.LinkStatus;

public class BrokenLinkListFilterDto : PagedResultRequestDto
{
    public int RootPageId { get; set; }

    public string SearchText { get; set; }

    public string HttpStatusCode { get; set; }

    public DateTime? BrokenSinceStartDate { get; set; }

    public DateTime? BrokenSinceEndDate { get; set; }
    
    public DateTime? LastCheckedStartDate { get; set; }

    public DateTime? LastCheckedEndDate { get; set; }

    public List<int> ExcludedPropertyIds { get; set; }
}