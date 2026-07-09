using EPiServer.Shell.ObjectEditing;
using System;

namespace Ericsson.Core.Business.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public abstract class MetadataPropertyModifierBaseAttribute : Attribute
    {
        public abstract bool ShouldCheck { get; }

        public abstract bool FilterProperties(ExtendedMetadata metadata);
        public abstract void ModifyMetadata(ExtendedMetadata metadata);

    }
}
