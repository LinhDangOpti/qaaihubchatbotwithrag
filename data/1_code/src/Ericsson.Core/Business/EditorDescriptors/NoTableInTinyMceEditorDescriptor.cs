using System;
using System.Collections.Generic;
using EPiServer.Cms.TinyMce.Core;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Business.EditorDescriptors;

/// <summary>
/// Use for xhtmlstring property that don't use table tools in tiny mce editor
/// </summary>
[EditorDescriptorRegistration(UIHint = UIHint, TargetType = typeof(XhtmlString))]
public class NoTableInTinyMceEditorDescriptor : XhtmlStringEditorDescriptor
{
    public const string UIHint = "NoTableTinyMceClassHint";

    public NoTableInTinyMceEditorDescriptor(ServiceAccessor<TinyMceConfiguration> tinyMceConfiguration) : base(tinyMceConfiguration)
    {
    }

    public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
    {
        base.ModifyMetadata(metadata, attributes);

        var settings = (TinyMceSettings)metadata.EditorConfiguration["settings"];

        if(settings == null) return;

        settings.AddDefaultSizes()
            .AddPlugin("media wordcount anchor code searchreplace fullscreen lists")
            .Toolbar(
                "epi-link anchor | epi-personalized-content | cut copy pastetext | removeformat | fullscreen code | forecolor",
                "bold superscript subscript | numlist bullist styles undo redo | searchreplace")
            .StyleFormats(new { title = "Normal", format = "p" },
                new { title = "Heading 2", format = "h2" },
                new { title = "Heading 3", format = "h3" },
                new { title = "Heading 4", format = "h4" },
                new { title = "Heading 5", format = "h5" },
                new { title = "EDS Table", classes = "eds-table", selector = "table" }); ;
    }
}