using Ericsson.Core.WebApi.Models;
using System.Net.Http;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Blocks.Forms.Validators;

namespace Ericsson.Core.WebApi.Interfaces
{
    /// <summary>
    /// helper for setting up configuration for api
    /// </summary>
    public interface IApiHelper
    {
        AuthorizationResult ExtractAuthorizationResponseToModel(HttpResponseMessage response);
        string Base64Encode(string plainText);
        ReCaptchaResponse ValidateCaptcha(string verifyUrl, string secretKey, string response);
    }
}