using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Interfaces;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(
        GUID = "cf500df7-a115-42d6-b6c5-c6587ab33e47", DisplayName = "PDF file",
        Description = "PDF file media type.", GroupName = TypeGroupNames.Default)]
    [MediaDescriptor(ExtensionString = "pdf")]
    public class PdfFile : GenericMedia, IMediaSearchEngineSetting
    {
        [Searchable(false)]
        [Display(GroupName = TabGroupNames.Settings, Order = 100)]
        [CultureSpecific]
        [SelectOne(SelectionFactoryType = typeof(FileSearchEngineVisibilitySelectionFactory))]
        public virtual string SearchEngineVisibility { get; set; }

        [ScaffoldColumn(false)]
        public override bool IndexingDisabled { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
        }
    }
}