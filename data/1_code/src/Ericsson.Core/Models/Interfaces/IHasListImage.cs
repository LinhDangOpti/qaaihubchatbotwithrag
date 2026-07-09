using EPiServer.Core;
namespace Ericsson.Core.Models.Interfaces
{
    public interface IHasListImage
    { 
        string ListHeading { get; set; }
        ContentReference ListImage { get; set; } 
        string ListImageAltText { get; set; }
    }
}