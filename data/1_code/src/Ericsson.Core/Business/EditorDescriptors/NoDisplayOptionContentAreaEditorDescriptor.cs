using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    /// <summary>
    /// Editor descriptor for a content area without any block display options.
    /// </summary>
    /// <seealso cref="EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors.ContentAreaEditorDescriptor" />
    [EditorDescriptorRegistration(TargetType = typeof(ContentArea), UIHint = UiHint)]
    public class NoDisplayOptionContentAreaEditorDescriptor: ContentAreaEditorDescriptor
    {
        public const string UiHint = "NoDisplayOptionContentArea";

        public NoDisplayOptionContentAreaEditorDescriptor()
        {
            ClientEditingClass = "ericsson/editors/noDisplayOptionContentArea/contentArea";
        }

        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            base.ModifyMetadata(metadata, attributes);
            metadata.OverlayConfiguration["customType"] = "ericsson/editors/noDisplayOptionContentArea/contentAreaOverlay";
        }
    }
}
