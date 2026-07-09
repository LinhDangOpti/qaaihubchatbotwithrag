namespace Ericsson.Website.Plugins.FileIndexSettingManager.Models
{
    public class GetAssetInfoRequestModel
    {
        public int RootId { get; set; }
        public bool AlsoSearchInSubfolders { get; set; }
    }
}