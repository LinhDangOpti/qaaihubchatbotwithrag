using System.Collections.Generic;

namespace Ericsson.Website.WebApi.Models.Entities;

public class ProductModel : ApiContentModel
{
    public string ProductName { get; set; }

    public string Code { get; set; }

    public string Description { get; set; }

    public string PageUrl { get; set; }

    public string Media { get; set; }
    
    public Dictionary<string, List<string>> RAppFilters { get; set; }
    
    public ProductModel()
    {
    }
    
    public ProductModel(ProductModel cloningModel)
    {
        ProductName = cloningModel.ProductName;
        Code = cloningModel.Code;
        Media = cloningModel.Media;
        PageUrl = cloningModel.PageUrl;
        Description = cloningModel.Description;
        RAppFilters = cloningModel.RAppFilters;
    }
}