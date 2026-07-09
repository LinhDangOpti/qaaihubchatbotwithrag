using System.Net;

namespace Ericsson.Application.Contracts.DatabaseExecutor.LinkStatus;

public class SoftLinkDto
{
    public long Id { get; set; }

    public long OwnerContentId { get; set; }

    public string LinkUrl { get; set; }

    public int LinkType { get; set; }
    
    public int? OwnerLanguageId { get; set; }

    public int? ReferencedLanguageId { get; set; }
    
    public DateTime? LastCheckedDate { get; set; }

    public DateTime? FirstDateBroken { get; set; }
    
    public HttpStatusCode? HttpStatusCode { get; set; }
    
    public WebExceptionStatus? LinkStatus { get; set; }

    public int? OwnerPropertyDefinitionId { get; set; }
}