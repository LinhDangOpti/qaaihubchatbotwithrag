namespace Ericsson.Application.Contracts.DatabaseExecutor.OrphanPages;

public class ContentSummaryInfoDto
{
    public int ContentId { get; set; }

    public Guid ContentGuid { get; set; }

    public int ContentTypeId { get; set; }
}