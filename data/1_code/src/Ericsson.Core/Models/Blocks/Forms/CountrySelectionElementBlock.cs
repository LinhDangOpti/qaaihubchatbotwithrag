using EPiServer.DataAnnotations;
using EPiServer.Forms.Core;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Helpers;
using System.Collections.Generic;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks.Forms
{
    [ContentType(GUID = "5b7bd272-2b00-46ca-a4f8-26865c2fc2ca", 
        DisplayName = "Country selection", Description = "Country selection form element", 
        GroupName = "Custom Elements", Order = 2920)]
    [SiteImageUrl(StaticGraphicsFolderPath + "itemsection-element-icon.png")]
    public class CountrySelectionElementBlock : ElementBlockBase
	{
        public IEnumerable<SelectItem> CountryList => DataHelpers.GetCountrySelectItems();
	}
}