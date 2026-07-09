using EPiServer.DataAbstraction;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.Linq;
namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Selection factory for content type dropdown list in site settings. Mostly used for content recommendation settings.
    /// </summary>
    public class ContentTypeSelectionFactory(IContentTypeRepository contentTypeRepository) : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            var contentTypes = contentTypeRepository.List();
            var availableContentTypes = contentTypes
                .Where(ct => ct.ModelType?.IsAssignableTo(typeof(PublicContentPage)) == true)
                .OrderBy(type => type.LocalizedName)
                .ToList();
            
            return availableContentTypes.Select(x => new SelectItem()
            {
                Value = x.ID,
                Text = x.LocalizedName
            }).ToList();
        }
    }
}