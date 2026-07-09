using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using EPiServer;
using EPiServer.Core;
using EPiServer.Forms.Core;
using EPiServer.Forms.Core.Data;
using EPiServer.Forms.Core.Internal;
using EPiServer.Forms.Core.Models;
using EPiServer.Forms.EditView.Models.Internal;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Forms.Implementation.Elements.BaseClasses;
using EPiServer.Framework;
using EPiServer.ServiceLocation;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Core.Business.EPiForms;

/// <summary>
/// Because of Replace function in base class duplicate $ sign in message. The issue should be fixed by product team.
/// We can't wait until the issues will be fixed. So I override Replace function to remove duplication  
/// </summary>
[ServiceConfiguration(ServiceType = typeof (CustomPlaceHolderService), Lifecycle = ServiceInstanceScope.Singleton)]
public class CustomPlaceHolderService : PlaceHolderService
{
    private readonly Injected<FormRepository> _formRepository;
    private readonly Injected<IContentLoader> _contentLoader;
    private readonly Injected<FormDataRepository> _formDataRepository;
    
    public override string Replace(string template, IEnumerable<PlaceHolder> placeHolders, bool performHtmlEncode)
    {
        Validator.ThrowIfNull(nameof (template), (object) template);
        Validator.ThrowIfNull(nameof (placeHolders), (object) placeHolders);
        if (!placeHolders.Any<PlaceHolder>())
            return template;
        Dictionary<string, string> replacements = new Dictionary<string, string>();
        placeHolders = this.RemoveDuplicatedPlaceHolder(placeHolders);
        replacements = placeHolders.ToDictionary<PlaceHolder, string, string>((Func<PlaceHolder, string>) (p => string.Format("::{0}::", (object) p.Key)), (Func<PlaceHolder, string>) (p => !performHtmlEncode ? p.Value ?? string.Empty : WebUtility.HtmlEncode(p.Value ?? string.Empty)));
        replacements = replacements.Concat<KeyValuePair<string, string>>((IEnumerable<KeyValuePair<string, string>>) placeHolders.ToDictionary<PlaceHolder, string, string>((Func<PlaceHolder, string>) (p => string.Format("#{0}#", (object) p.Key)), (Func<PlaceHolder, string>) (p => !performHtmlEncode ? p.Value ?? string.Empty : WebUtility.HtmlEncode(p.Value ?? string.Empty)))).ToDictionary<KeyValuePair<string, string>, string, string>((Func<KeyValuePair<string, string>, string>) (r => r.Key), (Func<KeyValuePair<string, string>, string>) (r => r.Value));
        return Regex.Replace(template, string.Join("|", replacements.Keys.Select<string, string>((Func<string, string>) (k => Regex.Escape(k.ToString()))).ToArray<string>()), (MatchEvaluator) (v => replacements.FirstOrDefault<KeyValuePair<string, string>>((Func<KeyValuePair<string, string>, bool>) (r => r.Key.Equals(v.Value, StringComparison.OrdinalIgnoreCase))).Value), RegexOptions.IgnoreCase | RegexOptions.Compiled);
    }
    
    private IEnumerable<PlaceHolder> RemoveDuplicatedPlaceHolder(
        IEnumerable<PlaceHolder> placeHolders)
    {
        return placeHolders.GroupBy<PlaceHolder, string>((Func<PlaceHolder, string>) (x => x.Key)).Select<IGrouping<string, PlaceHolder>, PlaceHolder>((Func<IGrouping<string, PlaceHolder>, PlaceHolder>) (x => x.FirstOrDefault<PlaceHolder>()));
    }

    protected override IEnumerable<PlaceHolder> GetFormElementsPlaceHolders(FormContainerBlock container, HttpRequest requestBase)
    {
        var defaultPlaceholders = base.GetFormElementsPlaceHolders(container, requestBase);

        var customPlaceholders = defaultPlaceholders.ToList();

        var extraPlaceHolders = GetSelectElementChoicesPlaceHolders(container);
        
        customPlaceholders.AddRange(extraPlaceHolders);
        
        return customPlaceholders;
    }

    /// <summary>
    /// By default, Epiform supports placeholder for value of select element. Business want to get choice's value as
    /// a placeholder also. 
    /// </summary>
    /// <param name="container">Current form container block</param>
    /// <returns>List of select element choices's value</returns>
    private IEnumerable<PlaceHolder> GetSelectElementChoicesPlaceHolders(FormContainerBlock container)
    {
        var extraPlaceHolders = new List<PlaceHolder>();
        
        var friendlyNames = _formRepository.Service.GetFriendlyNameInfos(container, typeof(IExcludeInSubmission));

        foreach (var info in friendlyNames)
        {
            var contentId = info.ElementId.Replace("__field_", "");

            if (_contentLoader.Service.TryGet<SelectionElementBlockBase<OptionItem>>(new ContentReference(contentId), out var selectionElementBlockBase))
            {
                extraPlaceHolders.Add(new PlaceHolder($"{info.FriendlyName}{Global.EpiFormSelectElementChoicePlaceholderSuffix}", ""));
            }
        }
        
        return extraPlaceHolders;
    }
}