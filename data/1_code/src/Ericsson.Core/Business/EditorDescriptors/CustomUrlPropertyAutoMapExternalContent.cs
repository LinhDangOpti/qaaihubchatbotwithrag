using EPiServer;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business.EditorDescriptors
{
    /// <summary>
    /// If editor use external link to Cms content, map the link to CMS content
    /// </summary>
    [EditorDescriptorRegistration(TargetType = typeof(Url), UIHint = UrlPropertyAutoMapExternalContentHint, EditorDescriptorBehavior = EditorDescriptorBehavior.OverrideDefault)]
    internal class CustomUrlPropertyAutoMapExternalContent : UrlEditorDescriptor
    {
        public const string UrlPropertyAutoMapExternalContentHint = nameof(CustomUrlPropertyAutoMapExternalContent);

        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            metadata.ClientEditingClass =
                "ericsson/editors/CustomUrlProperty/url-property-auto-map-external-to-content";
            base.ModifyMetadata(metadata, attributes);
        }
    }
}