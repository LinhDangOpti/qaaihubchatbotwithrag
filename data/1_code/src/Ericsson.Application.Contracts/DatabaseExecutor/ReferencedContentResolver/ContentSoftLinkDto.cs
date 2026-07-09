namespace Ericsson.Application.Contracts.DatabaseExecutor.ReferencedContentResolver;

public class ContentSoftLinkDto
{
    public int ContentId { get; set; }

    public int WorkContentId { get; set; }

    public int LanguageBranchId { get; set; }

    public string LinkURL { get; set; }

    public string Name { get; set; }
}