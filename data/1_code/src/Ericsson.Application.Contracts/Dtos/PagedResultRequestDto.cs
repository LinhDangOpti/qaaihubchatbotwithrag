using System.ComponentModel.DataAnnotations;
using Ericsson.Application.Contracts.Dtos.Interfaces;

namespace Ericsson.Application.Contracts.Dtos;

public class PagedResultRequestDto : IPagedResultRequest
{
    [Range(0, int.MaxValue)]
    public virtual int SkipCount { get; set; }
    
    [Range(0, int.MaxValue)]
    public virtual int MaxResultCount { get; set; }
}