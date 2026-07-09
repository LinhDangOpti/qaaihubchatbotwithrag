using EPiServer.Core;
using Ericsson.Core.ContentProviders.Models;

namespace Ericsson.Core.ContentProviders.Services.Validations
{
    /// <summary>
    /// Validate global content in current provider
    /// </summary>
    internal interface IContentValidate
    {
        /// <summary>
        /// check if content is valid in current provider or not
        /// </summary>
        /// <param name="content">content needs to check</param>
        /// <param name="newsProviderSetting">current setting of provider</param>
        /// <returns></returns>
        public bool IsValidate(IContent content, INewsProviderSetting newsProviderSetting);
    }
}
