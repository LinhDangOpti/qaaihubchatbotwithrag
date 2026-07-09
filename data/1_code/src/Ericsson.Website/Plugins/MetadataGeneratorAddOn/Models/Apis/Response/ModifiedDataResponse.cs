using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;

public class ModifiedDataResponse<TOutT> where TOutT : BaseItemResult
{
    public string Summary { get; set; }

    public string SuccessMessage { get; set; }

    public string ErrorMessage { get; set; }

    public List<string> ErrorList { get; set; }

    public List<TOutT> ItemResultDetail { get; set; }

    public bool IsSuccess => ErrorList?.Any() != true;

    public string ModifiedDate { get; set; }
}