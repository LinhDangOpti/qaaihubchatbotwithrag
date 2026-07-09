using EPiBootstrapArea;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(DisplayName = "FAQ", GUID = "a33dd3ad-f801-481e-a532-2be35b018b8d",
    Description = "Expandable layout for questions and answers with microdata to make it eligible for rich result on search engines.",
    Order = 75,
    GroupName = TypeGroupNames.Content)]
[SiteImageUrl(StaticGraphicsFolderPath + "text-with-image.png")]
[DefaultDisplayOption(ContentAreaTags.HalfWidth)]
public class MicrodataFaqBlock : SiteBlockData
{
    [Display(Name = "FAQ", Description = "Add 1-5 items by clicking +", GroupName = SystemTabNames.Content, Order = 10)]
    [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<FaqItem>))]
    [CultureSpecific]
    public virtual IList<FaqItem> FaqItems { get; set; }
}