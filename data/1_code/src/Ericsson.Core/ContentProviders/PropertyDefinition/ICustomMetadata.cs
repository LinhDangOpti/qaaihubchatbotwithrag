using EPiServer.Shell.ObjectEditing;

namespace Ericsson.Core.ContentProviders.PropertyDefinition;

/// <summary>
/// Modify metadata of property, usually use to add values for dojo 
/// </summary>
public interface ICustomMetadata
{
    /// <summary>
    /// modify metadata for property
    /// </summary>
    /// <param name="metadata"></param>
    void BuildCustomMetadata(ExtendedMetadata metadata);
}