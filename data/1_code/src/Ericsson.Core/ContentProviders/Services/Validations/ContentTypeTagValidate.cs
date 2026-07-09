using EPiServer.Core;
using EPiServer.ServiceLocation;
using Ericsson.Core.ContentProviders.Models;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.ContentProviders.Services.Validations
{

    /// <summary>
    /// Content type validator, check if content type tag is valid in current provider or not
    /// </summary>
    [ServiceConfiguration(typeof(IContentValidate))]
    public class ContentTypeTagValidate : IContentValidate
    {
        public bool IsValidate(IContent content, INewsProviderSetting newsProviderSetting)
        {
            // content is valid if selected content type of provider setting contains content type tag 
            return content is PublicContentPage publicContentPage &&
                   newsProviderSetting.AvailableTypesReferences?.Contains(publicContentPage.ContentTypeTag) == true;
        }
    }
}
