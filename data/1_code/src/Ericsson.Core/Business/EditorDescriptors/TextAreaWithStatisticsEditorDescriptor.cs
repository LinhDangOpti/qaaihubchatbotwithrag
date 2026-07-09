using System;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors;

[EditorDescriptorRegistration(TargetType = typeof(string), UIHint = "TextAreaWithStatistics")]
public class TextAreaWithStatisticsEditorDescriptor : EditorDescriptor
{
    public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
    {
        ClientEditingClass = "ericsson/editors/TextAreaWithStatistics/TextAreaWithStatistics";
        base.ModifyMetadata(metadata, attributes);
    }
}