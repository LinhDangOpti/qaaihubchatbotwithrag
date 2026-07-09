using Ericsson.Core.ContentProviders.Models.Enum;
using System.Threading.Tasks;

namespace Ericsson.Core.ContentProviders.Models;


/// <summary>
/// News Provider index result information
/// </summary>
public class Result
{
    
    /// <summary>
    /// Index status
    /// </summary>
    public IndexStatus Status { get; set; }

    /// <summary>
    /// error message
    /// </summary>
    public string ErrorMessage { get; set; }

    public static Result Success => new() { Status = IndexStatus.Success };

    public static Result Empty => new() { Status = IndexStatus.None };

    public static Result Error(string message = null) => new()
    {
        ErrorMessage = message ?? "Index item error",
        Status = IndexStatus.Fail
    };

    public static Task<Result> FromSuccess => Task.FromResult(Success);

    public static Task<Result> FromEmpty => Task.FromResult(Empty);

    public static Task<Result> FromError(string message) => Task.FromResult(Error(message));

}