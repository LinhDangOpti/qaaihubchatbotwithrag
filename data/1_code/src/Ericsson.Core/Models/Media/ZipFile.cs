using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(
        GUID = "d41d1f56-5441-4b78-b084-3c05edbca809",
        DisplayName = "Zip file",
        Description = "Zip files media type",
        GroupName = TypeGroupNames.Default)]
    [MediaDescriptor(ExtensionString = "zip")]
    public class ZipFile : GenericMedia
    {
        public override bool IndexingDisabled
        {
            get => true;
        }
    }
}