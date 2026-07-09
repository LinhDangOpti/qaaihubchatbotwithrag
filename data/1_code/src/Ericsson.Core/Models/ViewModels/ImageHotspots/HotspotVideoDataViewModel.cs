namespace Ericsson.Core.Models.ViewModels.ImageHotspots
{
    public class HotspotVideoDataViewModel
    {
        public string EntryId { get; set; }
        public int PartnerId { get; set; }
        public int UiConfId { get; set; }

        public HotspotVideoDataViewModel(string entryId, int partnerId, int uiConfId)
        {
            EntryId = entryId;
            PartnerId = partnerId;
            UiConfId = uiConfId;
        }
    }
}