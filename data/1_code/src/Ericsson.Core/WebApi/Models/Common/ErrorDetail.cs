#nullable enable
namespace Ericsson.Core.WebApi.Models.Common;

public class ErrorDetail
{
    public string Id { get; set; } = null!;

    public string Message { get; set; } = null!;
}