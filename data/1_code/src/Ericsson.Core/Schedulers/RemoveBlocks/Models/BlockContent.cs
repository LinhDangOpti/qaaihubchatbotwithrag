using System;

namespace Ericsson.Core.Schedulers.RemoveBlocks.Models
{
    public class BlockContent
    {
        public int BlockId { get; set; }
        public string BlockName { get; set; }
        public string BlockType { get; set; }
        public DateTime SavedTime { get; set; }
    }
}
