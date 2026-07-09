using System.Collections.Generic;
using EPiServer.Web;

namespace Ericsson.Core.Schedulers.RemoveImagesCropUnused.Models
{

    public class RemoveImageStatus
    {
        public SiteDefinition SiteDefinition { get; set; }

        public List<ImageContent> ImageContents { get; set; } = new();
        
        public string GlobalError { get; set; }

    }
    public class ImageContent
    {
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public string BlockType { get; set; }
        public string Site { get; set; }
        
        public string ErrorMessage { get; set; }
        
        public bool HasError { get; set; }

        public override string ToString()
        {
            var info = $"Content: \"{BlockName}\"-{BlockId}-{BlockType}";
            if (HasError)
            {
                info += $" error: {ErrorMessage}";
            }
            else
            {
                info += $" success";
            }

            return info;

        }
    }

}