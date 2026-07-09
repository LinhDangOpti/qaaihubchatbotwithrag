using System;
using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;

namespace Ericsson.Core.Models.Properties.BackgroundColor
{
    [EditorDescriptorRegistration(TargetType = typeof(string), UIHint = UIHint.BackgroundColor)]
    [EditorDescriptorRegistration(TargetType = typeof(string), UIHint = UIHint.BackgroundColor_DarkLight)]
    public class BackgroundColorEditorDescriptor : EditorDescriptor
    {
        public class UIHint
        {
            public const string BackgroundColor = "BackgroundColor";
            public const string BackgroundColor_DarkLight = "BackgroundColor_DarkLight";
        }

        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            SelectionFactoryType = typeof(BackgroundColorSelectionFactory);
            ClientEditingClass = "epi-cms/contentediting/editors/SelectionEditor";
            base.ModifyMetadata(metadata, attributes);
        }
    }
}