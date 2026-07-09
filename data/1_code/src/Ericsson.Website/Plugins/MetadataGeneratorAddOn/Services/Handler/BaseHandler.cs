using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.ServiceLocation;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Request;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.Apis.Response;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Metadata;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.MetadataSetting;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Handler;

public abstract class BaseHandler<TInT, TOutT> : IBaseHandler<TInT, TOutT> where TInT : ContentBaseModel where TOutT : BaseItemResult
{
    protected readonly IMetadataService MetadataService;
    protected MetadataSettingModel MetadataSettingModel { get; }

    protected BaseHandler()
    {
        MetadataService = ServiceLocator.Current.GetInstance<IMetadataService>();
        MetadataSettingModel = ServiceLocator.Current.GetInstance<IMetadataSettingService>()?.GetSettingModel();
        ArgumentNullException.ThrowIfNull(MetadataSettingModel);
    }

    public abstract TOutT ModifiedItem(TInT item, ref DateTime modifiedDate);

    public ModifiedDataResponse<TOutT> GetResult(ModifiedRequest<TInT> modifiedRequest)
    {
        var successMessage = new List<string>();
        var failMessage = new List<string>();

        var modifiedDate = modifiedRequest.ModifiedDate;
        var itemsResponse = new List<TOutT>();

        foreach (var item in modifiedRequest.ModifiedItems.OfType<TInT>())
        {
            var itemResult = ModifiedItem(item, ref modifiedDate);
            var itemMessage = $"{item.PageName} ({item.Language})";
            switch (itemResult.StatusEnum)
            {
                case Status.Success:
                    successMessage.Add(itemMessage);
                    break;
                case Status.Error:
                    failMessage.Add(itemMessage);
                    break;
            }

            itemsResponse.Add(itemResult);
        }

        MetadataService.UpdateModifiedDate(modifiedDate);

        var result = new ModifiedDataResponse<TOutT>()
        {
            ErrorMessage = $"{(failMessage.Any() ? $"Update fail {string.Join(", ", failMessage)}" : "")}",
            ErrorList = failMessage,
            SuccessMessage = $"{(successMessage.Any() ? $"Update success {string.Join(", ", successMessage)}" : "")}",
            ItemResultDetail = itemsResponse,
            ModifiedDate = modifiedDate.ToString("yyyy-MM-dd HH:mm:ss")
        };
        return result;
    }
}