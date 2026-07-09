using System.Collections.Generic;
using EPiServer.Core;

namespace Ericsson.Core.Models.ContentRef;

public class ContentRefGroupByLang
{
    public List<ContentReference> ContentReferences { get; set; }
    public string Language { get; set; }
}