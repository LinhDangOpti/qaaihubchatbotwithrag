using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Links;

namespace Ericsson.Core.Models.ViewModels.PageCards;

public class CardItemModel
{
    public string Title { get; set; }

    public string Description { get; set; }

    public List<TagModel> Tags { get; set; }

    public ListItemModel LinkItem { get; set; }
}