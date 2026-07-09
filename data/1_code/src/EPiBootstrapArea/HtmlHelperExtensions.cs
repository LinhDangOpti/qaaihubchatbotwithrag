using EPiServer.Core;
using EPiServer.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;

namespace EPiBootstrapArea
{
    public static class HtmlHelperExtensions
    {
        internal static bool? GetFlagValueFromViewData(this IHtmlHelper htmlHelper, string key)
        {
            return htmlHelper.ViewContext.ViewData.GetValueFromDictionary(key);
        }

        internal static string GetValueFromViewData(this IHtmlHelper htmlHelper, string key)
        {
            return htmlHelper.ViewContext.ViewData.GetValueFromDictionary<string>(key);
        }

        public static DisplayOption GetDisplayOption(this IHtmlHelper htmlHelper, ContentData content)
        {
            if(htmlHelper == null)
                throw new ArgumentNullException(nameof(htmlHelper));

            if(content == null)
                throw new ArgumentNullException(nameof(content));

            if (htmlHelper.ViewContext.ViewData.ContainsKey(Constants.CurrentDisplayOptionKey))
                return htmlHelper.ViewContext.ViewData[Constants.CurrentDisplayOptionKey] as DisplayOption;

            return htmlHelper.ViewContext.ViewData.ContainsKey(Constants.CurrentDisplayOptionKey)
                       ? htmlHelper.ViewContext.ViewData[Constants.CurrentDisplayOptionKey] as DisplayOption
                       : null;
        }

        public static int BlockIndex(this IHtmlHelper htmlHelper)
        {
            return (int?)htmlHelper.ViewData[Constants.BlockIndexViewDataKey] ?? -1;
        }

        public static int GetBlockUnitWidth(this IHtmlHelper htmlHelper, ContentData content)
        {
            if (htmlHelper == null)
                throw new ArgumentNullException(nameof(htmlHelper));

            if (content == null)
                throw new ArgumentNullException(nameof(content));

            if (htmlHelper.ViewContext.ViewData.ContainsKey(Constants.BlockUnitWidth))
                return Convert.ToInt32(htmlHelper.ViewContext.ViewData[Constants.BlockUnitWidth]);

            return htmlHelper.ViewContext.ViewData.ContainsKey(Constants.BlockUnitWidth)
                ? Convert.ToInt32(htmlHelper.ViewContext.ViewData[Constants.BlockUnitWidth])
                : 12;
        }
        

    }
}
