using System.Collections.Generic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Request;

public class DeleteRequest : ModifiedRequest<DeleteQPageModel>
{
    public override List<DeleteQPageModel> ModifiedItems { get; set; }
}