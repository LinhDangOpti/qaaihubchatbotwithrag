using System.Collections.Generic;
using EPiServer.Cms.Shell.UI.Rest;

namespace Ericsson.Website.Reports.LinkStatus.Models;

public class UpdateResult : PropertiesUpdateResult
{
    public UpdateResult()
    {
    }

    public UpdateResult(PropertiesUpdateResult result)
    {
        Successful = result.Successful;
        SavedContentLink = result.SavedContentLink;
        Properties = result.Properties;
        ValidationErrors = result.ValidationErrors;
    }

    public string ErrorMessage { get; set; }
    public List<CreateUpdatedPropertyResult> CreateUpdatedPropertyResults { get; set; }
}