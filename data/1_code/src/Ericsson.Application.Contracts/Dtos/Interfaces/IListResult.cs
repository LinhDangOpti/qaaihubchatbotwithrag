namespace Ericsson.Application.Contracts.Dtos.Interfaces;

public interface IListResult<T>
{
    IReadOnlyList<T> Items { get; set; }
}