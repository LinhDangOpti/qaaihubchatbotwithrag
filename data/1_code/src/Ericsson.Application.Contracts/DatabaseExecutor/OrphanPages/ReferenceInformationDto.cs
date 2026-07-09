namespace Ericsson.Application.Contracts.DatabaseExecutor.OrphanPages;

public class ReferenceInformationDto
{
    public int OwnerId { get; set; }

    public int? OwnerLanguageId { get; set; }

    public int? ReferenceId { get; set; }

    public int? ReferencedLanguageId { get; set; }
    
    public string? OwnerName { get; set; }
    
    public string? ReferencedName { get; set; }

    public int? ReferenceType { get; set; }

    public Guid ReferencedGuid { get; set; }
}