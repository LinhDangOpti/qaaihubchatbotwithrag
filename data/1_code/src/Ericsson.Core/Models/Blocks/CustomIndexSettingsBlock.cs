using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;

namespace Ericsson.Core.Models.Blocks;

[ContentType(
    GUID = "E18480AD-0687-4A60-85BB-97E93534CA8F",
    AvailableInEditMode = false)]
public class CustomIndexSettingsBlock : BlockData
{
    [Display(GroupName = SystemTabNames.Content, Order = 10)]
    public virtual bool EnableIndexSetting { get; set; }
    
    [Display(GroupName = SystemTabNames.Content, Order = 100)]
    public virtual IList<ContentReference> IndexRoots { get; set; }

    [Display(GroupName = SystemTabNames.Content, Order = 200)]
    public virtual IList<ContentReference> SkipIndexRoots { get; set; }

    [Display(GroupName = SystemTabNames.Content, Order = 500)]
    [AutoSuggestSelection(typeof(IndexableContentTypesQueryableFactory))]
    [Required]
    public virtual string ContentType { get; set; }

    [Display(GroupName = SystemTabNames.Content, Order = 600)]
    public virtual bool IndexAllLanguages { get; set; }

    [Display(GroupName = SystemTabNames.Content, Order = 700)]
    [AutoSuggestSelection(typeof(LanguagesQueryableFactory))]
    public virtual IEnumerable<string> IndexLanguages { get; set; }

}