using Ericsson.Application.Contracts.Dtos.Interfaces;

public interface IPagedResult<T> : IListResult<T>
{
    int TotalCount { get; set; }
}