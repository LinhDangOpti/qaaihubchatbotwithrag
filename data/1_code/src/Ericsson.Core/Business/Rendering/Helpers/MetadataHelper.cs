using EPiServer.Shell.ObjectEditing;
using System;
using System.Linq;

namespace Ericsson.Core.Business.Rendering.Helpers
{
    internal static class MetadataHelper
    {
        public static void HideProperties(this ExtendedMetadata metadata, string fieldToHide)
        {
            var fieldOfContent = metadata.Properties.FirstOrDefault(f =>
                f.PropertyName.Equals(fieldToHide, StringComparison.OrdinalIgnoreCase));
            if (fieldOfContent == null)
            {
                return;
            }

            fieldOfContent.ShowForDisplay = false;
            fieldOfContent.ShowForEdit = false;
        }
    }
}
