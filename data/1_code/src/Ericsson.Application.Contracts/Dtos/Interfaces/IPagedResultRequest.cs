namespace Ericsson.Application.Contracts.Dtos.Interfaces;

public interface IPagedResultRequest
{
    int SkipCount { get; set; }
    
    int MaxResultCount { get; set; }
}