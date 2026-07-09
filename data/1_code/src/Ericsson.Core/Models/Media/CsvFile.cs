using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;

namespace Ericsson.Core.Models.Media
{
    [ContentType(
           GUID = "DAB971D2-E51B-4713-88AE-86EE81A0BA07",
           DisplayName = "CSV file",
           Description = "CSV media file type. Supports .csv extension.")]
    [MediaDescriptor(ExtensionString = "csv")]
	public class CsvFile : GenericMedia
    {
        public override bool IndexingDisabled
        {
            get => true;
        }
    }
}