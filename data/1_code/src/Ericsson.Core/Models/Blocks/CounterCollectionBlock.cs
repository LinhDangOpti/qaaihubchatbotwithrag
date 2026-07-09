using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Qbank.Connector.Core.Web;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Counter Collection Block", GUID = "C7234505-CD9E-4348-8E59-79027588A750",
        Description = "",
        Order = 40,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "counter-ticker-block.png")]
    [AllowedBlocksInTinyMce]
    public class CounterCollectionBlock : SiteBlockData, IFullWidthBlock, IAllowedInXhtmlString
    {
        
        [CultureSpecific]
        [Display(Name = "Heading", GroupName = TabGroupNames.Content, Order = 90)]
        public virtual string Heading { get; set; }
                
        [CultureSpecific]
        [Display(Name = "Background image", GroupName = TabGroupNames.Content, Order = 200)]
        [UIHint(UIHint.QBankMedia)]
        public virtual ContentReference BackgroundImage { get; set; }
        
        [Display(Name = "Counter", Description = "1-10 tickers side by side", GroupName = SystemTabNames.Content, Order = 500)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<CounterItem>))]
        [CultureSpecific]
        public virtual IList<CounterItem> Counters { get; set; }
    }

}