using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Models.Blocks;

namespace Ericsson.Core.Models.ViewModels.Blocks;

public class CurtainBlockViewModel: BlockViewModel<CurtainBlock>
{
    public CurtainBlockViewModel(CurtainBlock currentBlock) : base(currentBlock)
    {
    }
    
    public IList<CurtainDetailViewModel> Items { get; set; }
}

public class CurtainDetailViewModel
{
    public string Heading { get; set; }
    
    public string SubHeading { get; set; }
    
    public string Preamble { get; set; }
    
    public string ImageUrl { get; set; }
    
    public ContentReference ImageReference { get; set; }
    
    public string ImageAltText { get; set; }
    
    public LinkItem LinkItem { get; set; }
    
    public bool IsActive { get; set; }
}