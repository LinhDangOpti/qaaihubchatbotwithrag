using EPiServer.Core;

namespace Ericsson.Core.Models.Interfaces
{
    public interface ISynchronizable
    {
        PageReference Original { get; set; }
    }
}
