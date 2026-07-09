using System;
using System.Collections.Generic;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Request;

public abstract class ModifiedRequest<TIntT> where TIntT : ContentBaseModel
{
    public abstract List<TIntT> ModifiedItems { get; set; }
    public DateTime ModifiedDate { get; set; }
}