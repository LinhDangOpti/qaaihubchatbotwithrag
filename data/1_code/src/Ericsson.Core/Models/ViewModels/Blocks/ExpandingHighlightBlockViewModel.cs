using System.Collections.Generic;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks;

public class ExpandingHighlightBlockViewModel: BlockViewModel<ExpandingHighlightBlock>
{
    public ExpandingHighlightBlockViewModel(ExpandingHighlightBlock currentBlock) : base(currentBlock)
    {
    }
    
    public IList<ExpandingHighlightItemViewModel> Items { get; set; }
    
    public int ActiveIndex { get; set; }
}

public class ExpandingHighlightItemViewModel
{
    public string Title { get; set; }
    
    public string SubTitle { get; set; }
    
    public string Description { get; set; }
    
    public string ImageUrl { get; set; }
    
    public string ImageAltText { get; set; }
    
    public bool IsActive { get; set; }
    
    public LinkItem LinkItem { get; set; }
}