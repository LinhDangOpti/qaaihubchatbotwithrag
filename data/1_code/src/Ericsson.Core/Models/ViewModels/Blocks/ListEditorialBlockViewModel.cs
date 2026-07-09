using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Links;
using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.Blocks
{
    public class ListEditorialBlockViewModel : BlockViewModel<ListEditorialBlock>
    {
        public ListEditorialBlockViewModel(ListEditorialBlock currentBlock) : base(currentBlock)
        {

        }

        public List<ListItemModel> Data { get; set; }
    }
}