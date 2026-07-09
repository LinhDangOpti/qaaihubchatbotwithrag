using EPiServer.Shell;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    /// <summary>
    /// Use to show a big text box editor for Editors
    /// </summary>
    [EditorDescriptorRegistration(TargetType = typeof(string), UIHint = "FloatingString")]
    public class FloatingStringEditorDescriptor : EditorDescriptor
    {
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            base.ModifyMetadata(metadata, attributes);
            metadata.CustomEditorSettings["uiWrapperType"] = UiWrapperType.Floating;
            metadata.EditorConfiguration.Add("class", "epiLargeTextBox");
        }
    }
}