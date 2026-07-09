using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Forms.Core;
using EPiServer.Forms.Core.Data;
using EPiServer.Forms.Core.Internal;
using EPiServer.Forms.Core.Models;
using EPiServer.Forms.EditView.Models.Internal;
using EPiServer.Forms.Helpers.Internal;
using EPiServer.Forms.Implementation.Elements.BaseClasses;
using EPiServer.ServiceLocation;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Business.EPiForms;

public class EpiFormCustomPlaceHolderProvider : IPlaceHolderProvider
{
    private readonly Injected<IFormDataRepository> _formDataRepository;
    private readonly Injected<FormRepository> _formRepository;
    private readonly Injected<IContentLoader> _contentLoader;
    
    private const string TempDataSuffix = "_TempData";
    
    /// <summary>
    /// Get label of submission select or multiselect value and replace it in placeholder. 
    /// </summary>
    public IEnumerable<PlaceHolder> ProcessPlaceHolders(IEnumerable<PlaceHolder> availablePlaceHolders, FormIdentity formIden,
        HttpRequest requestBase = null, Submission submissionData = null, bool performHtmlEncode = true)
    {
        var formContainerBlock = formIden.GetFormBlock();
        
        var friendlyNames = _formRepository.Service
            .GetFriendlyNameInfos(formContainerBlock, typeof(IExcludeInSubmission))
            .ToList();
        
        foreach (var ph in availablePlaceHolders)
        {
            if (!ph.Key.EndsWith(Global.EpiFormSelectElementChoicePlaceholderSuffix, StringComparison.Ordinal))
                continue;
            
            // Handle logic for " || Choice" placeholder 
            var selectElementFriendlyName = ph.Key.Replace(Global.EpiFormSelectElementChoicePlaceholderSuffix, "");
                
            var friendlyNameInfo = friendlyNames.FirstOrDefault(i =>
                i.FriendlyName.Equals(selectElementFriendlyName, StringComparison.OrdinalIgnoreCase));

            if (friendlyNameInfo == null || submissionData == null) continue;
            
            var selectElementSubmissionData = submissionData.Data[friendlyNameInfo.ElementId] as string;
                    
            if(selectElementSubmissionData == null)
                continue;
                    
            var contentId = friendlyNameInfo.ElementId.Replace("__field_", "");

            if (!_contentLoader.Service.TryGet<SelectionElementBlockBase<OptionItem>>(new ContentReference(contentId),
                    out var selectElementBlock)) continue;
            
            var selectedOptions = selectElementBlock.Items
                .Where(i => i.Value.Equals(selectElementSubmissionData))
                .ToList();

            var elementTempDataKey = $"{friendlyNameInfo.ElementId}{TempDataSuffix}";
            
            //
            // In Single select mode
            // In case selected option's value are used by other options. We can't get it from SelectionElementBlock,
            // we need to get it from FormData of requestBase (__field_xxxxx_TempData). The value in FormData is set by
            // client side script when user select an option. It can make sure the correct value will be shown in placeholder.
            // 
            if (selectedOptions.Count > 1)
            {
                // Get selected option in FormData of requestBase instead
                requestBase.Form.TryGetValue(elementTempDataKey, out var selectedOptionValue);

                if (selectedOptionValue.Any())
                {
                    ph.Value = selectedOptionValue.ToString();
                }
            }
            else if (selectedOptions.Count == 1)
            {
                ph.Value = selectedOptions[0].Caption;
            }
            // In Multiple select mode
            // Submission data will be value_1,value_2,value_3...
            else
            {
                if (selectElementSubmissionData.Contains(","))
                {
                    var options = selectElementSubmissionData
                        .Split(',')
                        .Select(
                            i => selectElementBlock.Items.FirstOrDefault(o => o.Value.Equals(i)))
                        .Where(o => o != null)
                        .ToList();
                    ph.Value = string.Join(", ", options.Select(o => o.Caption));
                }
            }
        }
        
        return availablePlaceHolders;
    }

    public int Order { get; set; }
    public IEnumerable<PlaceHolder> ExtraPlaceHolders { get; }
}