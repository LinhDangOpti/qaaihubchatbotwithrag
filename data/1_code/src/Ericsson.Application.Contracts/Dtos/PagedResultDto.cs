namespace Ericsson.Application.Contracts.Dtos;

[Serializable]
public class PagedResultDto<T> : ListResultDto<T>, IPagedResult<T>
{
    public int TotalCount { get; set; }
    
    public PagedResultDto()
    {

    }
    
    public PagedResultDto(int totalCount, IReadOnlyList<T> items)
        : base(items)
    {
        TotalCount = totalCount;
    }
}