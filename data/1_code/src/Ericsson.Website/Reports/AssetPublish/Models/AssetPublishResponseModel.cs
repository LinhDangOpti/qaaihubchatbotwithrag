using System.Collections.Generic;

namespace Ericsson.Website.Reports.AssetPublish.Models;

public class AssetPublishResponseModel
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int Total { get; set; }

    public IList<AssetPublishModel> Data { get; set; }

    public bool Success { get; set; }
}