using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.ContentProviders.PropertyDefinition;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.ContentProviders.EditorDescription;

/// <summary>
/// custom drop and drag dialog, can drop and drag even when another dialog is opening
/// </summary>
/// <typeparam name="T"></typeparam>
public class CustomCollectionEditorDialogDragDropDescriptor<T> : CollectionEditorDescriptor<T> where T : class, new()
{
    public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
    {
        metadata.ClientEditingClass = "ericsson/editors/collection-editor-drag-drop";
        base.ModifyMetadata(metadata, attributes);
        var instance = Activator.CreateInstance<T>() as ICustomMetadata;
        instance?.BuildCustomMetadata(metadata);
    }
}