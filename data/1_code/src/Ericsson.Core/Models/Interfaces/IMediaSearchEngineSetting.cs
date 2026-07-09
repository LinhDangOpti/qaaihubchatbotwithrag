using EPiServer.Core;
using EPiServer.Data.Entity;

namespace Ericsson.Core.Models.Interfaces
{
    public interface IMediaSearchEngineSetting : IContentMedia, IChangeTrackable, IReadOnly
    {
        string SearchEngineVisibility { get; set; }
    }
}