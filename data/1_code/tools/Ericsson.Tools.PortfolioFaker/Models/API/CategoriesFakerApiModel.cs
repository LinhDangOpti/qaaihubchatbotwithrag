using Newtonsoft.Json;

namespace Ericsson.Tools.PortfolioFaker.Models.API;

[Serializable]
public class CategoriesFakerApiModel
{
    [JsonProperty("categories")]
    public List<CategoryFakerApiModel> Categories { get; set; }
}

[Serializable]
public class CategoryFakerApiModel
{
    public string Code { get; set; }

    public string CreatedTime { get; set; }

    public string ModifidedTime { get; set; }

    public string Name { get; set; }

    public List<RelatedCategoryFakerApiModel> ParentCategories { get; set; }
    
    public List<RelatedCategoryFakerApiModel> SubCategories { get; set; }
}

[Serializable]
public class RelatedCategoryFakerApiModel
{
    public string Code { get; set; }
    public string Name { get; set; }
}