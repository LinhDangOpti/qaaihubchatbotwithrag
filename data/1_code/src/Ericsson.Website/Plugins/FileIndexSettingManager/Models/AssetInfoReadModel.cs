using Ericsson.Core.Models.Interfaces;
using System.IO;

namespace Ericsson.Website.Plugins.FileIndexSettingManager.Models
{
    public class AssetInfoReadModel
    {
        public int ContentId { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public string Extension { get; set; }
        public string SearchEngineVisibility { get; set; }

        public AssetInfoReadModel(IMediaSearchEngineSetting media)
        {
            ContentId = media.ContentLink.ID;
            Name = media.Name;
            Extension = Path.GetExtension(media.Name);
            SearchEngineVisibility = media.SearchEngineVisibility;
        }
    }
}