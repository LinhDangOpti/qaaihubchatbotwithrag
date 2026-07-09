using EPiServer.Core;
using EPiServer.Web;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EPiBootstrapArea
{
    internal class ContentAreaItemContext : IDisposable
    {
        private readonly ViewDataDictionary _viewData;

        public ContentAreaItemContext(ViewDataDictionary viewData, ContentAreaItem contentAreaItem, 
            string templateTag, IEnumerable<DisplayModeFallback> fallbacks)
        {
            _viewData = viewData;
            var displayOption = contentAreaItem.LoadDisplayOption() ?? new DisplayOption
                                                                       {
                                                                           Id = Guid.NewGuid().ToString(),
                                                                           Name = "Unknown"
                                                                       };

            if (!_viewData.ContainsKey(Constants.CurrentDisplayOptionKey))
            {
                _viewData.Add(Constants.CurrentDisplayOptionKey, displayOption);
            }
            else
            {
                _viewData[Constants.CurrentDisplayOptionKey] = displayOption;
            }

            // Add block unit width (1 -> 12) to view data so that we can get this value from block's view
            var fallback = fallbacks.FirstOrDefault(f => f.Tag == templateTag);
            var columnWidth = fallback?.LargeScreenWidth ?? 12;
            if (!_viewData.ContainsKey(Constants.BlockUnitWidth))
            {
                _viewData.Add(Constants.BlockUnitWidth, columnWidth);
            }
            else
            {
                _viewData[Constants.BlockUnitWidth] = columnWidth;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if(!disposing)
                return;

            _viewData.Remove(Constants.CurrentDisplayOptionKey);
            _viewData.Remove(Constants.BlockUnitWidth);
        }
    }
}
