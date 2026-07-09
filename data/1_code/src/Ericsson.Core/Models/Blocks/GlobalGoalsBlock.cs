using System.Collections.Generic;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using EPiBootstrapArea;
using EPiServer;
using EPiServer.Cms.Shell.Json.Internal;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Properties.GoalSelector;
using Newtonsoft.Json;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Global goals", GUID = "e81e5dce-60c5-4414-8266-41eaca4d7854",
        Description = "",
        Order = 80,
        GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "global-goals-block.png")]
    [DefaultDisplayOption(ContentAreaTags.HalfWidth)]
    public class GlobalGoalsBlock : SiteBlockData
    {
        [Display(Name = "Goals", Order = 100, GroupName = TabGroupNames.Content)]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<Goal>))]
        [ClientEditor(ClientEditingClass = "ericsson/editors/FriendlyUrlItemCollectionEditor")]
        [FriendlyUrlItemList(nameof(Goal.Link), nameof(Goal.ContentName))]
        [CultureSpecific]
        public virtual IList<Goal> Goals { get; set; }
    }


    public class Goal
    {
        [SelectOne(SelectionFactoryType = typeof(GoalSelectionFactory))]
        [Display(Name = "Type of goal")]
        [Required]
        public virtual string Type { get; set; }

        [JsonConverter(typeof(UrlConverter))]
        public virtual Url Link { get; set; }

        [ScaffoldColumn(false)]
        public virtual string ContentName { get; set; }
    }
}