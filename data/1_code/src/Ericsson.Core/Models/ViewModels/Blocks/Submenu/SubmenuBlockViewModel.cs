using Ericsson.Core.Models.Blocks;
using System.Collections.Generic;
namespace Ericsson.Core.Models.ViewModels.Blocks.Submenu
{
    public class SubmenuBlockViewModel : BlockViewModel<SubmenuBlock>
    {
        public IEnumerable<SubmenuItemViewModel> SubmenuItemViewModels { get; set; }
        public SubmenuBlockViewModel(SubmenuBlock currentBlock) : base(currentBlock)
        {
        }
    }
}