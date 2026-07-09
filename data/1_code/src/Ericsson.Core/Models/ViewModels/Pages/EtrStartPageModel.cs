using System.Collections.Generic;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Models.ViewModels.Pages;

public class EtrStartPageModel : PageViewModel<EtrStartPage>
{
    public IList<PublicContentPage> StartHeroContentList { get; set; }

    public string HeroImageUrl { get; set; }

    public EtrStartPageModel(EtrStartPage currentPage) : base(currentPage)
    {
    }
}