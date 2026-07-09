using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Request;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels;
using System;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Handler
{
    public interface IBaseHandler<TInT, TOutT> where TInT : ContentBaseModel where TOutT : BaseItemResult
    {
        TOutT ModifiedItem(TInT item, ref DateTime modifiedDate);
        ModifiedDataResponse<TOutT> GetResult(ModifiedRequest<TInT> modifiedRequest);
    }
}
