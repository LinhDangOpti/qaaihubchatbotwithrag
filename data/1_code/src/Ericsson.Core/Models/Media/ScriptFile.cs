using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
	[ContentType(GUID = "b3ff1515-a347-42d3-9726-009fbe47adef",
		   DisplayName = "Script file",
		   Description = "Script files media type. Supports js",
		   GroupName = TypeGroupNames.Default)]
	[MediaDescriptor(ExtensionString = "js")]
	public class ScriptFile : GenericMedia
    {
        public override bool IndexingDisabled
        {
            get => true;
        }
    }
}