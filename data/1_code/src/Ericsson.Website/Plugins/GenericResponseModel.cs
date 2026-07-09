#nullable enable
namespace Ericsson.Website.Plugins
{
    /// <summary>
    /// Generic response model for plugin apis.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class GenericResponseModel<T>
    {
        private const string Success = "SUCCESS";

        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        /// <summary>
        /// Quickly construct a success response.
        /// </summary>
        public GenericResponseModel()
        {
            IsSuccess = true;
            Message = Success;
        }

        /// <summary>
        /// Quickly construct a success response.
        /// </summary>
        /// <param name="data"></param>
        public GenericResponseModel(T? data)
        {
            IsSuccess = true;
            Message = Success;
            Data = data;
        }

        /// <summary>
        /// Quickly construct a success response.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="message"></param>
        public GenericResponseModel(T? data, string message)
        {
            IsSuccess = true;
            Data = data;
            Message = message;
        }
    }
}