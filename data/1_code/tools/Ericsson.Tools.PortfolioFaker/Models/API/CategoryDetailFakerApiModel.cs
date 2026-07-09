using Ericsson.Core.Schedulers.ProductCatalog.Models.Service;
using Newtonsoft.Json;

namespace Ericsson.Tools.PortfolioFaker.Models.API;

[Serializable]
public class CategoryDetailFakerApiModel
{
    public List<int> CategoryTags { get; set; }

    public string CreationTime { get; set; }

    public string Description { get; set; }

    public string Heading { get; set; }

    public string Image { get; set; }
    
    public string ImageAltText { get; set; }

    public List<string> Keywords { get; set; }

    public string MetaRobots { get; set; }

    public string ModifiedTime { get; set; }

    public string PageTitle { get; set; }

    public string Preamble { get; set; }

    public string Thumbnail { get; set; }

    public string ThumbnailAltText { get; set; }

    public string Classification { get; set; }
    
    public List<CategoryDetailBenefitFakerApiModel> Benefits { get; set; }
    
    public List<CategoryDetailCustomTabFakerApiModel> CustomTabs { get; set; }
    
    public List<CategoryDetailHighlightFakerApiModel> Highlights { get; set; }
    
    public List<CategoryDetailDocumentFakerApiModel> Eridocs { get; set; }

    public List<CategoryDetailLinkFakerApiModel> Links { get; set; }

    public CategoryDetailErkPlayIdFakerApiModel ErkPlayId { get; set; }
}

[Serializable]
public class CategoryDetailErkPlayIdFakerApiModel
{
    public string Code { get; set; }

    public string KalturaId { get; set; }

    public string ObjectId { get; set; }

    public string ThumbUrl { get; set; }
}

[Serializable]
public class CategoryDetailHighlightFakerApiModel
{
    public string Header { get; set; }
    public IList<string> Types { get; set; }
    public string Image { get; set; }
    public string PreambleText { get; set; }
    public string Url { get; set; }
    public string UrlText { get; set; }
}

[Serializable]
public class CategoryDetailLinkFakerApiModel
{
    public string Url { get; set; }
    public string UrlText { get; set; }
}

[Serializable]
public class CategoryDetailDocumentFakerApiModel
{
    public string Description { get; set; }
    public string DocumentNumber { get; set; }
    public string DocumentType { get; set; }
    public string Format { get; set; }
    public string ObjectId { get; set; }
    public string Revision { get; set; }
    public long Size { get; set; }
    public string Url { get; set; }
}

[Serializable]
public class CategoryDetailCustomTabFakerApiModel
{
    public string Name { get; set; }
    public string Content { get; set; }
    public int SortOrder { get; set; }
}

[Serializable]
public class CategoryDetailBenefitFakerApiModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int SortOrder { get; set; }
}