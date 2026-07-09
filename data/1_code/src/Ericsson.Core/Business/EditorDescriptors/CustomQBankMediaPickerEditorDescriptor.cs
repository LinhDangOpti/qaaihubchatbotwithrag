using System;
using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;

namespace Ericsson.Core.Business.EditorDescriptors;

/// <summary>
/// Context: Business want to display QBank Id on EditorGUI instead of clicking into an image
/// Solution: Override Qbank Media Picker js file
/// </summary>
public class CustomQBankMediaPickerEditorDescriptor : EditorDescriptor
{
    public override void ModifyMetadata(
        ExtendedMetadata metadata,
        IEnumerable<Attribute> attributes)
    {
        ClientEditingClass = "ericsson/Editors/QBankMediaPicker"; 
        base.ModifyMetadata(metadata, attributes);
    }
}