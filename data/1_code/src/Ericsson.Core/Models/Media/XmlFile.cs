using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;

namespace Ericsson.Core.Models.Media
{
    [ContentType(
           GUID = "b3cc3415-a347-43c3-9726-009fcd56adef",
           DisplayName = "XML file",
           Description = "XML media file type. Supports .xml extension.")]
    [MediaDescriptor(ExtensionString = "xml")]
	public class XmlFile : GenericMedia
    {
        public override bool IndexingDisabled
        {
            get => true;
        }
    }
}