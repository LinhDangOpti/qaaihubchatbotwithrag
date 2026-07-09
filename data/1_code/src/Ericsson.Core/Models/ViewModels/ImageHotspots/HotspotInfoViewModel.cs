namespace Ericsson.Core.Models.ViewModels.ImageHotspots
{
    /// <summary>
    /// Used to send information of one hotspot of one image to the view.
    /// </summary>
    public class HotspotInfoViewModel
    {
        public HotspotCoordinatesViewModel Coordinates { get; set; }
        public HotspotDefinitionViewModel Definitions { get; set; }
        public string ReadableType { get; set; }
    }
}