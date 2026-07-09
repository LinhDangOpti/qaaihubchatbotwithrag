using System;
using System.Collections.Generic;
using EPiServer.Cms.TinyMce.Core;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;

namespace Ericsson.Core.Business.EditorDescriptors
{
    [EditorDescriptorRegistration(UIHint = CustomTinyNoClassHint, TargetType = typeof(XhtmlString))]
    internal class CustomTinyMceNoClassEditorDescriptor : XhtmlStringEditorDescriptor
    {
        public const string CustomTinyNoClassHint = "CustomTinyNoClassHint";
        public CustomTinyMceNoClassEditorDescriptor(ServiceAccessor<TinyMceConfiguration> tinyMceConfiguration) : base(tinyMceConfiguration)
        {
        }

        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            metadata.ClientEditingClass = "ericsson/editors/custom-tiny-no-class";
            base.ModifyMetadata(metadata, attributes);
        }
    }
}
