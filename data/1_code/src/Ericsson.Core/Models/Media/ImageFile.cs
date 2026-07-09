using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(GUID = "0A89E464-56D4-449F-AEA8-2BF774AB8730", DisplayName = "Image file",
        Description = "Image media type as jpg, jpeg, jpe, ico, gif, bmp, png, svg", GroupName = TypeGroupNames.Default)]
    [MediaDescriptor(ExtensionString = "jpg,jpeg,jpe,ico,gif,bmp,png,svg")]
    public class ImageFile : ImageData, IIndexingDisable, IMediaSearchEngineSetting
    {
        [Display(Name = "Title", Order = 10, GroupName = TabGroupNames.Content)]
        public virtual string Title { get; set; }

        [Display(Name = "Description", Order = 20, GroupName = TabGroupNames.Content)]
        public virtual string Description { get; set; }

        [Display(Name = "Copyright", Order = 30, GroupName = TabGroupNames.Content)]
        public virtual string Copyright { get; set; }

        /// <summary>
        /// Gets or sets the content type tag for the item.
        /// </summary>
        [Display(Name = "Content type tags", Order = 40, GroupName = TabGroupNames.Content)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReferenceAttribute]
        public virtual PageReference ContentTypeTag { get; set; }

        /// <summary>
        /// Gets or sets the content tags for the item.
        /// </summary>
        [Display(Name = "Category tags", Order = 50, GroupName = TabGroupNames.Content)]
        [AllowedTypes(typeof(TagPage))]
        [CategoryContainerReference]
        public virtual IList<ContentReference> CategoryTags { get; set; }

        [ScaffoldColumn(false)]
        [Display(Name = "Noindex", Description = "Mark to set X-Robots-Tag header with noindex",
            Order = 60, GroupName = TabGroupNames.Settings)]
        public virtual bool IndexingDisabled { get; set; }

        [Display(Name = "Width", Description = "Width in px", Order = 2000, GroupName = TabGroupNames.Settings)]
        [ReadOnly(true)]
        public virtual int Width { get; set; }

        [Display(Name = "Height", Description = "Height in px", Order = 2001, GroupName = TabGroupNames.Settings)]
        [ReadOnly(true)]
        public virtual int Height { get; set; }

        [Searchable(false)]
        [Display(GroupName = TabGroupNames.Settings, Order = 100)]
        [CultureSpecific]
        [SelectOne(SelectionFactoryType = typeof(FileSearchEngineVisibilitySelectionFactory))]
        public virtual string SearchEngineVisibility
        {
            get
            {
                string propValue = this.GetPropertyValue(image => image.SearchEngineVisibility);
                if (!string.IsNullOrEmpty(propValue))
                {
                    return propValue;
                }

                return this.GetPropertyValue(image => image.IndexingDisabled) ? RobotConfiguration.NoindexNofollow : RobotConfiguration.IndexFollow;
            }

            set => this.SetPropertyValue(image => image.SearchEngineVisibility, value);
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
        }
    }
}
