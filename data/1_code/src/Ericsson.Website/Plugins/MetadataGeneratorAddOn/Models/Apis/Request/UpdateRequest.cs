using System.Collections.Generic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Request;

public class UpdateRequest : ModifiedRequest<UpdateQPageModel>
{
    public override List<UpdateQPageModel> ModifiedItems { get; set; }
}