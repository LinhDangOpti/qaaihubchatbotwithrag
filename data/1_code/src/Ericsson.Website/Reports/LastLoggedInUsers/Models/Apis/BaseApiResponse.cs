#nullable enable
namespace Ericsson.Website.Reports.LastLoggedInUsers.Models.Apis
{
    public class BaseApiResponse<T>
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }

        public string? ErrorMessage { get; set; }

        public static BaseApiResponse<T> Success(T data)
        {
            return new BaseApiResponse<T>()
            {
                Data = data,
                IsSuccess = true
            };
        }

        public static BaseApiResponse<T> Error(string? message, T? data = default)
        {
            return new BaseApiResponse<T>()
            {
                Data = data,
                IsSuccess = false,
                ErrorMessage = message
            };
        }
    }
}
