using System.Linq;
using Advanced.CMS.ExternalReviews;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Helpers
{
    public static class ViewDataHelper
    {
        public static bool IsItemInXhtml(this ViewDataDictionary viewData)
        {
            return !IsItemInContentArea(viewData);
        }

        public static bool IsItemInContentArea(this ViewDataDictionary viewData)
        {
            if (viewData != null && viewData.ContainsKey(EPiBootstrapArea.Constants.IsInContentArea))
                return true;

            return false;
        }

        public static bool IsInEditMode()
        {
            var contextModeResolver = ServiceLocator.Current.GetService<IContextModeResolver>();
            return contextModeResolver?.CurrentMode == ContextMode.Edit;
        }

        public static bool IsInExternalReviewState()
        {
            var externalReviewState = ServiceLocator.Current.GetInstance<ExternalReviewState>();
            return externalReviewState != null && externalReviewState.IsInExternalReviewContext;
        }

        /// <summary>
        /// Concate all page's categories into string
        /// </summary>
        /// <param name="page">Current page</param>
        /// <returns></returns>
        public static string GetContentTags(this PublicContentPage page)
        {
            string contentTags = string.Empty;

            if (page is { ContentTags: not null } && page.ContentTags.Any())
            {
                var contentLocator = ServiceLocator.Current.GetInstance<ContentLocator>();

                var categories = contentLocator.GetPages<TagPage>(page.ContentTags).ToList();

                if (categories.Any())
                {
                    contentTags = categories.Aggregate("", (current, tagPage) => string.IsNullOrEmpty(current) ? tagPage.Name : $"{current}, {tagPage.Name}");
                }
            }
            
            return contentTags;
        }

        /// <summary>
        /// Concate all market tag pages into a string, seperate with comma
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public static string GetMarkets(this PublicContentPage page)
        {
            string markets = string.Empty;

            if (page is { MarketVisible: not null } && page.MarketVisible.Any())
            {
                var contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
                
                var marketTagPages = contentRepository
                    .GetItems(page.MarketVisible, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()))
                    .Cast<MarketTagPage>()
                    .ToList();
                
                if (marketTagPages.Any())
                {
                    markets = marketTagPages.Aggregate("", (current, page) => string.IsNullOrEmpty(current) ? page.MarketName : $"{current}, {page.MarketName}");
                }
            }
            
            return markets;
        }
        
        /// <summary>
        /// Concate internal tag into a string, seperated by comma
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public static string GetInternalTags(this PublicContentPage page)
        {
            string internalTags = string.Empty;

            if (page is { InternalTags: not null } && page.InternalTags.Any())
            {
                var contentLocator = ServiceLocator.Current.GetInstance<ContentLocator>();
                
                var internalTagPages = contentLocator.GetPages<TagPage>(page.InternalTags).ToList();

                if (internalTagPages.Any())
                {
                    internalTags = internalTagPages.Aggregate("", (current, page) => string.IsNullOrEmpty(current) ? page.Name : $"{current}, {page.Name}");
                }
            }
            
            return internalTags;
        }
    }
}