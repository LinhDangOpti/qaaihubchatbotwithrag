using Ericsson.Core.WebApi.Models.Authorization;

namespace Ericsson.Core.WebApi.Models
{
    public class AuthorizationResult : BaseResult
    {
        public AuthorizationResponse Response { get; set; }

       public static AuthorizationResult Error(string message)
       {
           return new AuthorizationResult
           {
               ResponseError = message,
               Succeeded = false
           };
       }
    }
}
