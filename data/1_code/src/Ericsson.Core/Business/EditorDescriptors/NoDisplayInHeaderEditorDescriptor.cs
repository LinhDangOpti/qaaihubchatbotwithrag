using EPiServer.Core;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [EditorDescriptorRegistration(UIHint = NoDisplayHeaderUI, TargetType = typeof(string))]
    internal class NoDisplayInHeaderEditorDescriptor : EditorDescriptor
    {
        public const string NoDisplayHeaderUI = "NoDisplayHeaderUI";
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            metadata.ShowForEdit = false;
            base.ModifyMetadata(metadata, attributes);
        }
    }
}