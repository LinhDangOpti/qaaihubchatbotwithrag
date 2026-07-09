using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.Translation;

namespace Ericsson.Core.Services.Interfaces.Translation;

public interface ITranslationPropertyService
{
    List<PropertyItem> ExtractProperties(IContent content);
}