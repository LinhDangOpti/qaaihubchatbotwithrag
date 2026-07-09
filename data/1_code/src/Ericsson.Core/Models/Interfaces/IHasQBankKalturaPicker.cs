using System.ComponentModel.DataAnnotations;
using EPiServer.Core;

namespace Ericsson.Core.Models.Interfaces
{
    /// <summary>
    /// Interface indicates that any inherited content type has a Kaltura Video / Audio picked by a QBank media picker.
    /// Validation should be placed on the type to ensure that Kaltura ID is in the media's metadata when it has been set.
    /// </summary>
    /// TODO: Create new property for manually entered Kaltura ID, so that it can be used in the content editor. Currently,
    /// each content type that implements this interface has its own Kaltura ID property, which is not ideal.
    public interface IHasQBankKalturaPicker
    {
        ContentReference QBankMediaFile { get; set; }

        /// <summary>
        /// Kaltura ID of the media in QBank will be stored in this property when saving the content.
        /// </summary>
        string QBankKalturaId { get; set; }
        
        /// <summary>
        /// Additional information about the media in Kaltura, such as media type, duration, description, title etc.
        /// They are stored as a JSON string.
        /// </summary>
        string KalturaMediaInformation { get; set; }
        
        /// <summary>
        /// Get the Kaltura ID from textbox.
        /// </summary>
        /// <returns></returns>
        string GetKalturaId();
    }
}
