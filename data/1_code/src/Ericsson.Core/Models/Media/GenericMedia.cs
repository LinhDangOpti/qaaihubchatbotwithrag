using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(GUID = "EE3BD195-7CB0-4756-AB5F-E5E223CD9820", DisplayName = "Generic file",
        Description = "The content media which doesn't have a specific content type", GroupName = TypeGroupNames.Default)]
    public class GenericMedia : MediaData, IIndexingDisable
    {
        [Display(Name = "Description", Order = 10, GroupName = TabGroupNames.Content)]
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the content type tag for the item.
        /// </summary>
        [Display(Name = "Content type tags", Order = 20, GroupName = TabGroupNames.Content)]
        [AllowedTypes(typeof(TagPage))]
        [ContentTypeContainerReferenceAttribute]
        public virtual PageReference ContentTypeTag { get; set; }

        /// <summary>
        /// Gets or sets the content tags for the item.
        /// </summary>
        [Display(Name = "Category tags", Order = 30, GroupName = TabGroupNames.Content)]
        [AllowedTypes(typeof(TagPage))]
        [CategoryContainerReference]
        public virtual IList<ContentReference> CategoryTags { get; set; }

        [Display(Name = "Noindex", Description = "Mark to set X-Robots-Tag header with noindex",
            Order = 40, GroupName = TabGroupNames.Settings)]
        public virtual bool IndexingDisabled { get; set; }
    }
}
