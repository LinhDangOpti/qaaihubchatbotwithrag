using System;
using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;

namespace Ericsson.Core.Business.EditorDescriptors;

[EditorDescriptorRegistration(TargetType = typeof(string), UIHint = "TextBoxWithStatistics")]
public class TextBoxWithStatisticsEditorDescriptor : EditorDescriptor
{
    public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
    {
        ClientEditingClass = "ericsson/editors/TextBoxWithStatistics/TextBoxWithStatistics";
        base.ModifyMetadata(metadata, attributes);
    }
}