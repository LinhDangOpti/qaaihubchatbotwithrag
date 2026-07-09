#nullable enable
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

public interface IReferencedPropertyService
{
    public object? UpdateReference(object? property, IUpdateInfo updateProperty, out int totalChanges);
}