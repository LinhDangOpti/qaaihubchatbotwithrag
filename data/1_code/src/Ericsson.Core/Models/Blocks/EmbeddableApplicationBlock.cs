using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Web;
using Ericsson.Core.Business.Attributes;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(DisplayName = "Embeddable application", GUID = "be568042-7fac-44dc-bb37-c931315eed7b",
        Description = "Create an embedded application within the page.",
        Order = 10,
        GroupName = TypeGroupNames.Specialized)]
    [SiteImageUrl(StaticGraphicsFolderPath + "embeddable-application-block.png")]
    public class EmbeddableApplicationBlock : SiteBlockData
    {

        /// <summary>
        /// Get or set embeddable package
        /// </summary>
        [Required]
        [Display(
            Name = "Embeddable Package",
            Description = "Package that contains application files, must be a zip file.",
            GroupName = TabGroupNames.Content,
            Order = 1)]
        [UIHint(UIHint.MediaFile)]
        [ZipFileValidation]
        public virtual ContentReference EmbeddablePackage { get; set; }

        /// <summary>
        /// Get or set last package work id
        /// This property will be filled when publish block, not in edit mode
        /// </summary>
        [Display(Name = "Last Package Work Id",
            GroupName = TabGroupNames.Content,
            Order = 2)]
        [ScaffoldColumn(false)]
        [Editable(false)]
        public virtual int LastPackageWorkId { get; set; }

        /// <summary>
        /// Get or set application configurations
        /// This is the copy of application manifest file
        /// </summary>
        [Display(Name = "Application Configurations",
            GroupName = TabGroupNames.Content,
            Order = 3)]
        [UIHint(UIHint.Textarea)]
        [ScaffoldColumn(false)]
        [Editable(false)]
        [NotShowInTranslationView]
        public virtual string ApplicationConfigurations { get; set; }

        /// <summary>
        /// Get or set main html content
        /// </summary>
        [Display(Name = "Main Html Content",
            GroupName = TabGroupNames.Content,
            Order = 4)]
        [UIHint(UIHint.Textarea)]
        [ScaffoldColumn(false)]
        [Editable(false)]
        [NotShowInTranslationView]
        public virtual string MainHtmlContent { get; set; }

        /// <summary>
        /// Get or set block asset folder
        /// A temporary asset folder id
        /// </summary>
        [ScaffoldColumn(false)]
        [Editable(false)]
        public virtual int TempAssetFolder { get; set; }
    }
}