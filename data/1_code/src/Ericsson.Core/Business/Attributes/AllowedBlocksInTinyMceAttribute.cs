using System;

namespace Ericsson.Core.Business.Attributes;

/// <summary>
/// Allowed blocks can be drag & drop into TinyMCE editor of specified page types
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class AllowedBlocksInTinyMceAttribute : Attribute
{
    // Content types that allowed this block in TinyMCE editor
    public Type[] AllowedContentTypes { get; set; }

    public AllowedBlocksInTinyMceAttribute(params Type[] allowedContentTypes)
    {
        AllowedContentTypes = allowedContentTypes;
    }
}