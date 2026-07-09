using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Business.Attributes;

namespace Ericsson.Core.Models.Pages.Abstractions
{
    /// <summary>
    /// All pages that show author related content
    /// </summary>
    public abstract class AuthorRelatedPage : ListablePage
    {
        [Display(Name = "Contributor", Description = "Add one or several contributor pages to display name, preamble and image on page.", Order = 500, GroupName = Global.TabGroupNames.Tags)]
        [AllowedTypes(typeof(ContributorPage))]
        [ContributorContainerReference]
        public virtual IList<ContentReference> ContributorTags { get; set; }
    }
}