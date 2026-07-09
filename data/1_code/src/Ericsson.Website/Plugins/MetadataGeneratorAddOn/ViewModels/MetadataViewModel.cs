using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels
{
    public class MetadataGeneratorModel
    {
        public IEnumerable<BasePageModel> Pages { get; set; }

        public PageDetailModel CurrentPageDetail { get; set; }

        public string ModifyDate { get; set; }

        public MetadataSettingModel Settings { get; set; }

        public bool HasData => Pages.Any(pages => pages.Pages.Any());
    }
}