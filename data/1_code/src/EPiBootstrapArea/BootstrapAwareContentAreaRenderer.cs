using Advanced.CMS.ExternalReviews;
using EPiBootstrapArea.Helpers;
using EPiBootstrapArea.Models.Styles;
using EPiBootstrapArea.Providers;
using EPiServer;
using EPiServer.Core;
using EPiServer.Web.Mvc.Html;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using EPiBootstrapArea.Models;

namespace EPiBootstrapArea
{
    public class BootstrapAwareContentAreaRenderer : ContentAreaRenderer
    {
        private static IEnumerable<DisplayModeFallback> _fallbacks;
        private IContent _currentContent;
        private Action<HtmlNode, ContentAreaItem, IContent> _elementStartTagRenderCallback;
        /// <summary>
        ///Staggered tag for TemplateDescriptor
        /// </summary>
        private const string Staggered = "Staggered";

        public BootstrapAwareContentAreaRenderer()
        {
            _fallbacks = DisplayOptionsHelper.GetAllDisplayOptions();
        }

        public string ContentAreaTag { get; private set; }

        public string DefaultContentAreaDisplayOption { get; private set; }

        protected void SetElementStartTagRenderCallback(Action<HtmlNode, ContentAreaItem, IContent> callback)
        {
            _elementStartTagRenderCallback = callback;
        }

        public override void Render(IHtmlHelper htmlHelper, ContentArea contentArea)
        {
            if(contentArea == null || contentArea.IsEmpty)
            {
                return;
            }

            // capture given CA tag (should be contentArea.Tag, but EPiServer is not filling that property)
            ContentAreaTag = htmlHelper.ViewData["tag"] as string;
            if(htmlHelper.ViewData.ModelMetadata.AdditionalValues.ContainsKey($"{nameof(DefaultDisplayOptionMetadataProvider)}__DefaultDisplayOption"))
            {
                DefaultContentAreaDisplayOption = htmlHelper.ViewData.ModelMetadata.AdditionalValues[$"{nameof(DefaultDisplayOptionMetadataProvider)}__DefaultDisplayOption"] as string;
            }

            var viewContext = htmlHelper.ViewContext;
            TagBuilder tagBuilder = null;

            if(!IsInEditMode() && ShouldRenderWrappingElement(htmlHelper))
            {
                tagBuilder = new TagBuilder(GetContentAreaHtmlTag(htmlHelper, contentArea));
                tagBuilder = AddNonEmptyCssClass(tagBuilder, viewContext.ViewData["cssclass"] as string);

                if(ConfigurationContext.Current.AutoAddRow)
                {
                    tagBuilder = AddNonEmptyCssClass(tagBuilder, "row");
                }
                viewContext.Writer.Write(tagBuilder.RenderStartTag());
            }

            // Display filtered item, restricted item and unpublished block if in external review context
            var externalReviewState =
                htmlHelper.ViewContext.HttpContext.RequestServices.GetService<ExternalReviewState>();
            var filteredItems = externalReviewState != null && externalReviewState.IsInExternalReviewContext ? 
                contentArea.ExternalReviewFilteredItems() : 
                contentArea.FilteredItems;
            
            RenderContentAreaItems(htmlHelper, filteredItems);

            if(tagBuilder == null)
            {
                return;
            }

            viewContext.Writer.Write(tagBuilder.RenderEndTag());
        }

        protected override void RenderContentAreaItems(IHtmlHelper htmlHelper, IEnumerable<ContentAreaItem> contentAreaItems)
        {
            var isRowSupported = htmlHelper.GetFlagValueFromViewData("rowsupport");
            var addRowMarkup = (!isRowSupported.HasValue && ConfigurationContext.Current.RowSupportEnabled) || (isRowSupported ?? false);

            var isFeaturedContent = htmlHelper.GetFlagValueFromViewData("featuredcontent");
            var renderFeaturedContent = (!isFeaturedContent.HasValue && ConfigurationContext.Current.FeaturedContentEnabled) || (isFeaturedContent ?? false);

            // there is no need to proceed if row rendering support & featured content is disabled
            if (!addRowMarkup && !renderFeaturedContent)
            {
                foreach (var contentAreaItem in contentAreaItems)
                    RenderContentAreaItem(htmlHelper, contentAreaItem,
                        GetContentAreaItemTemplateTag(htmlHelper, contentAreaItem),
                        GetContentAreaItemHtmlTag(htmlHelper, contentAreaItem),
                        GetContentAreaItemCssClass(htmlHelper, contentAreaItem));
                //base.RenderContentAreaItems(htmlHelper, contentAreaItems);
                return;
            }

            var items = contentAreaItems.ToList();

            // If this is a normal bootstrap aware content area.
            if (addRowMarkup)
            {
                var rowWidthState = 0;
                var itemInfos = items.Select(item =>
                {
                    var tag = GetContentAreaItemTemplateTag(htmlHelper, item);
                    var columnWidth = GetColumnWidth(tag);
                    rowWidthState += columnWidth;
                    return new
                    {
                        ContentAreaItem = item,
                        Tag = tag,
                        ColumnWidth = columnWidth,
                        RowWidthState = rowWidthState,
                        RowNumber = rowWidthState % 12 == 0 ? rowWidthState / 12 - 1 : rowWidthState / 12
                    };
                }).ToList();

                var rows = itemInfos.GroupBy(a => a.RowNumber, a => a.ContentAreaItem);
                foreach (var row in rows)
                {
                    var originalWriter = htmlHelper.ViewContext.Writer;
                    var tempWriter = new StringWriter();
                    htmlHelper.ViewContext.Writer = tempWriter;

                    try
                    {
                        foreach (var contentAreaItem in row)
                            RenderContentAreaItem(htmlHelper, contentAreaItem, 
                                GetContentAreaItemTemplateTag(htmlHelper, contentAreaItem), 
                                GetContentAreaItemHtmlTag(htmlHelper, contentAreaItem), 
                                GetContentAreaItemCssClass(htmlHelper, contentAreaItem));

                        //base.RenderContentAreaItems(htmlHelper, row);
                        var itemsHtml = htmlHelper.ViewContext.Writer.ToString();

                        if (!string.IsNullOrEmpty(itemsHtml))
                        {
                            originalWriter.Write($"<div class=\"row row{row.Key} {htmlHelper.GetValueFromViewData("rowcssclass")}\">");
                            originalWriter.Write(itemsHtml);
                            originalWriter.Write("</div>");
                        }
                    }
                    finally
                    {
                        htmlHelper.ViewContext.Writer = originalWriter;
                    }
                }
            }

            // If this is the featured contents section of blog start page.
            if (renderFeaturedContent)
            {
                if (items.Count > 0)
                {
                    var largeContent = items.FirstOrDefault();
                    var smallContents = items.Count > 1 ? items.Skip(1).ToList() : null;

                    // If the content area item number is more than one, divide the area to two divs render the small contents in the right div.
                    if (smallContents != null)
                    {
                        var originalWriter = htmlHelper.ViewContext.Writer;
                        htmlHelper.ViewContext.Writer = new StringWriter();

                        try
                        {
                            // Render the large content
                            RenderContentAreaItem(htmlHelper, largeContent, RenderingTags.FeaturedTemplate, "div", string.Empty);
                            var largeContentHtml = htmlHelper.ViewContext.Writer.ToString();

                            // Reset writer here to begin small contents
                            htmlHelper.ViewContext.Writer = new StringWriter();
                            foreach (var smallContent in smallContents)
                            {
                                RenderContentAreaItem(htmlHelper, smallContent, RenderingTags.SimpleTemplate, "div", string.Empty);
                            }
                            
                            var smallContentHtml = htmlHelper.ViewContext.Writer.ToString();

                            var halfWidthFeaturedCssClass = "lg-6 sm-12 xs-12"; /*remove mt-0 for horizontal*/

                            originalWriter.Write($"<div class=\"{htmlHelper.GetValueFromViewData("rowcssclass")}\">");
                            originalWriter.Write("<div class=\"row\">");
                            originalWriter.Write($"<div class=\"{halfWidthFeaturedCssClass}\">"); /*remove mt-0 for horizontal*/
                            originalWriter.Write(largeContentHtml);
                            originalWriter.Write("</div>");

                            originalWriter.Write($"<div class=\"{halfWidthFeaturedCssClass} featured-contents-right\">"); /*remove mt-0 for horizontal*/
                            originalWriter.Write(smallContentHtml);
                            originalWriter.Write("</div>");
                            originalWriter.Write("</div>");
                            originalWriter.Write("</div>");
                        }
                        finally
                        {
                            htmlHelper.ViewContext.Writer = originalWriter;
                        }
                    }
                    else
                    {
                        // If there is only one item => render the template with image and text side by side (single large item)
                        RenderContentAreaItem(htmlHelper, largeContent, RenderingTags.SingleTemplate, "div", string.Empty);
                    }
                }
            }
        }

        protected override void BeforeRenderContentAreaItemStartTag(TagBuilder tagBuilder, ContentAreaItem contentAreaItem)
        {
            base.BeforeRenderContentAreaItemStartTag(tagBuilder, contentAreaItem);
            AppendAttributes(tagBuilder, contentAreaItem);
        }

        private void AppendAttributes(TagBuilder tagBuilder, ContentAreaItem contentAreaItem)
        {
            try
            {
                var content = contentAreaItem.GetContent();
                if (content is IAttributeData attributeData)
                {
                    var attributes = attributeData.GetAttributesData();
                    if (attributes?.Any() == true)
                    {
                        foreach (var attribute in attributes)
                        {
                            tagBuilder.MergeAttribute(attribute.Key, attribute.Value, false);

                        }
                    }
                }
                if (content is IStyleConfig styleInline)
                {
                    var appendStyles = styleInline.GetStyleInline();
                    if (!string.IsNullOrWhiteSpace(appendStyles))
                    {
                        tagBuilder.MergeAttribute("style", appendStyles, false);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        protected override void RenderContentAreaItem(
            IHtmlHelper htmlHelper,
            ContentAreaItem contentAreaItem,
            string templateTag,
            string htmlTag,
            string cssClass)
        {
            var originalWriter = htmlHelper.ViewContext.Writer;
            var tempWriter = new HtmlAwareStringWriter();
            htmlHelper.ViewContext.Writer = tempWriter;

            try
            {
                // Flag to indicate that this item is rendered inside a content area.
                htmlHelper.ViewContext.ViewData[Constants.IsInContentArea] = true;

                htmlHelper.ViewContext.ViewData[Constants.BlockIndexViewDataKey] = (int?)htmlHelper.ViewContext.ViewData[Constants.BlockIndexViewDataKey] + 1 ?? 0;

                var content = contentAreaItem.GetContent();
                // if block inside content area is mark as no render, stop render block
                if (content is IRenderInContentArea {ShouldRender: false})
                {
                    return;
                }
                // persist selected DisplayOption for content template usage (if needed there of course)
                using (new ContentAreaItemContext(htmlHelper.ViewContext.ViewData, contentAreaItem, templateTag, _fallbacks))
                {
                    // NOTE: if content area was rendered with tag (Html.PropertyFor(m => m.Area, new { tag = "..." }))
                    // this tag is overridden if editor chooses display option for the block
                    // therefore - we need to persist original CA tag and ask kindly EPiServer to render block template in original CA tag context
                    var tag = string.IsNullOrEmpty(ContentAreaTag) ? templateTag : ContentAreaTag;

                    base.RenderContentAreaItem(htmlHelper, contentAreaItem, tag, htmlTag, cssClass);
                    var contentItemContent = tempWriter.ToString();
                    var hasEditContainer = htmlHelper.GetFlagValueFromViewData(Constants.HasEditContainerKey);

                    // we need to render block if we are in Edit mode
                    if(IsInEditMode() && (hasEditContainer == null || hasEditContainer.Value))
                    {
                        originalWriter.Write(contentItemContent);
                        return;
                    }

                    // add content id & name to html attribute
                    AddCustomAttributes(ref contentItemContent, content);

                    ProcessItemContent(contentItemContent, contentAreaItem, content, htmlHelper, originalWriter);
                }
            }
            finally
            {
                // restore original writer to proceed further with rendering pipeline
                htmlHelper.ViewContext.Writer = originalWriter;
            }
        }

        private void ProcessItemContent(string contentItemContent, ContentAreaItem contentAreaItem, IContent content, IHtmlHelper htmlHelper, TextWriter originalWriter)
        {
            HtmlNode blockContentNode = null;

            var shouldStop = CallbackOnItemNode(contentItemContent, contentAreaItem, content, ref blockContentNode);
            if(shouldStop)
                return;

            shouldStop = RenderItemContainer(contentItemContent, htmlHelper, originalWriter, ref blockContentNode);
            if(shouldStop)
                return;

            shouldStop = ControlItemVisibility(contentItemContent, content, originalWriter, ref blockContentNode);
            if(shouldStop)
                return;

            // finally we just render whole body
            originalWriter.Write(contentItemContent);
        }

        protected override string GetContentAreaItemCssClass(IHtmlHelper htmlHelper, ContentAreaItem contentAreaItem)
        {
            return GetItemCssClass(htmlHelper, contentAreaItem);
        }

        internal string GetItemCssClass(IHtmlHelper htmlHelper, ContentAreaItem contentAreaItem)
        {
            var tag = GetContentAreaItemTemplateTag(htmlHelper, contentAreaItem);
            var baseClasses = base.GetContentAreaItemCssClass(htmlHelper, contentAreaItem);

            return $"block {GetBlockCssClass(contentAreaItem)} {GetTypeSpecificCssClasses(contentAreaItem)} {GetCssClassesForTag(contentAreaItem, tag)} {tag} {baseClasses}";
        }

        protected string GetBlockCssClass(ContentAreaItem contentAreaItem)
        {
            var currentContent = GetCurrentContent(contentAreaItem);
            if (currentContent is IStyleConfig styleConfig)
            {
                var customClass = styleConfig.GetClassStyle();
                return customClass;
            }

            return string.Empty;
        }
        protected override string GetContentAreaItemTemplateTag(IHtmlHelper htmlHelper, ContentAreaItem contentAreaItem)
        {
            var templateTag = base.GetContentAreaItemTemplateTag(htmlHelper, contentAreaItem);
            if (!string.IsNullOrEmpty(templateTag) && templateTag != Staggered)
            {
                return templateTag;
            }

            // let's try to find default display options - when set to "Automatic" (meaning that tag is empty for the content)
            var currentContent = GetCurrentContent(contentAreaItem);
            var attribute = currentContent?.GetOriginalType().GetCustomAttribute<DefaultDisplayOptionAttribute>();

            if (attribute != null)
            {
                return attribute.DisplayOption;
            }

            // no default display option set in block definition using attributes
            // let's try to find - maybe developer set default one on CA definition
            return !string.IsNullOrEmpty(DefaultContentAreaDisplayOption)
                ? DefaultContentAreaDisplayOption
                : templateTag;
        }

        protected virtual IContent GetCurrentContent(ContentAreaItem contentAreaItem)
        {
            if (_currentContent == null || !_currentContent.ContentLink.CompareToIgnoreWorkID(contentAreaItem.ContentLink))
            {
                _currentContent = contentAreaItem.GetContent();
            }

            return _currentContent;
        }

        internal static int GetColumnWidth(string tag)
        {
            var fallback = _fallbacks.FirstOrDefault(f => f.Tag == tag);
            return fallback?.LargeScreenWidth ?? 12;
        }

        internal string GetCssClassesForTag(ContentAreaItem contentAreaItem, string tagName)
        {
            if(string.IsNullOrWhiteSpace(tagName))
            {
                tagName = ContentAreaTags.FullWidth;
            }

            var extraTagInfo = string.Empty;

            // try to find default display option only if CA was rendered with tag
            // passed in tag is equal with tag used to render content area - block does not have any display option set explicitly
            if(!string.IsNullOrEmpty(ContentAreaTag) && tagName.Equals(ContentAreaTag))
            {
                // we also might have defined default display options for particular CA tag (Html.PropertyFor(m => m.ContentArea, new { tag = ... }))
                var curentContent = GetCurrentContent(contentAreaItem);
                var defaultAttribute = curentContent?.GetOriginalType()
                                                     .GetCustomAttributes<DefaultDisplayOptionForTagAttribute>()
                                                     .FirstOrDefault(a => a.Tag == ContentAreaTag);

                if(defaultAttribute != null)
                {
                    tagName = defaultAttribute.DisplayOption;
                    extraTagInfo = tagName;
                }
            }

            var fallback = _fallbacks.FirstOrDefault(f => f.Tag == tagName)
                           ?? _fallbacks.FirstOrDefault(f => f.Tag == ContentAreaTags.FullWidth);

            if(fallback == null)
            {
                return string.Empty;
            }

            return $"{DisplayOptionsHelper.GetCssClassesForItem(fallback)}{(string.IsNullOrEmpty(extraTagInfo) ? string.Empty : $" {extraTagInfo}")}";
        }

        private static string GetTypeSpecificCssClasses(ContentAreaItem contentAreaItem)
        {
            var content = contentAreaItem.GetContent();
            var cssClass = content?.GetOriginalType().Name.ToLowerInvariant() ?? string.Empty;

            // ReSharper disable once SuspiciousTypeConversion.Global
            var customClassContent = content as ICustomCssInContentArea;
            if(customClassContent != null && !string.IsNullOrWhiteSpace(customClassContent.ContentAreaCssClass))
            {
                cssClass += $" {customClassContent.ContentAreaCssClass}";
            }

            return cssClass;
        }

        private void PrepareNodeElement(ref HtmlNode node, string contentItemContent)
        {
            if(node != null)
            {
                return;
            }

            var doc = new HtmlDocument();
            doc.Load(new StringReader(contentItemContent));
            node = doc.DocumentNode.ChildNodes.FirstOrDefault();
        }

        private bool CallbackOnItemNode(string contentItemContent, ContentAreaItem contentAreaItem, IContent content, ref HtmlNode blockContentNode)
        {
            // should we process start element node via callback?
            if(_elementStartTagRenderCallback == null)
            {
                return false;
            }

            PrepareNodeElement(ref blockContentNode, contentItemContent);
            if(blockContentNode == null)
            {
                return true;
            }

            // pass node to callback for some fancy modifications (if any)
            _elementStartTagRenderCallback.Invoke(blockContentNode, contentAreaItem, content);
            return false;
        }

        private bool RenderItemContainer(string contentItemContent, IHtmlHelper htmlHelper, TextWriter originalWriter, ref HtmlNode blockContentNode)
        {
            // do we need to control item container visibility?
            var renderItemContainer = htmlHelper.GetFlagValueFromViewData("hasitemcontainer");
            if(renderItemContainer.HasValue && !renderItemContainer.Value)
            {
                PrepareNodeElement(ref blockContentNode, contentItemContent);
                if(blockContentNode != null)
                {
                    originalWriter.Write(blockContentNode.InnerHtml);
                    return true;
                }
            }

            return false;
        }

        private bool ControlItemVisibility(string contentItemContent, IContent content, TextWriter originalWriter, ref HtmlNode blockContentNode)
        {
            // can block be converted to IControlVisibility? so then we might need to control block rendering as such
            // ReSharper disable once SuspiciousTypeConversion.Global
            var visibilityControlledContent = content as IControlVisibility;
            if(visibilityControlledContent == null)
                return false;

            PrepareNodeElement(ref blockContentNode, contentItemContent);

            if(blockContentNode != null)
            {
                if(string.IsNullOrEmpty(blockContentNode.InnerHtml.Trim(null)) && visibilityControlledContent.HideIfEmpty)
                    return true;

                originalWriter.Write(blockContentNode.OuterHtml);
                return true;
            }

            return false;
        }

        private void AddCustomAttributes(ref string contentItemContent, IContent content)
        {
            var doc = new HtmlDocument();
            doc.Load(new StringReader(contentItemContent));

            var divContainer = doc.DocumentNode.SelectSingleNode("//div");

            if (divContainer != null)
            {
                divContainer.Attributes.Add("data-content-id", content.ContentLink.ID.ToString());
                divContainer.Attributes.Add("data-content-name", content.Name);
                divContainer.Attributes.Add("data-content-tracking", "false");

                contentItemContent = doc.DocumentNode.OuterHtml;
            }
        }
    }
}
