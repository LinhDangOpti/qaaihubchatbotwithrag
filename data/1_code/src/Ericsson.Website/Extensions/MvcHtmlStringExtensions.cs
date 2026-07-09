using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.Web.Mvc.Html;
using EPiServer.Web;
using EPiServer.Web.Mvc.Html;
using Ericsson.Core.Services.Interfaces.Configuration;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Ericsson.Core;

namespace Ericsson.Website.Extensions
{
    public static class MvcHtmlStringExtensions
    {
        public static IHtmlContent FormatWithAdditionalViewData(this IHtmlContent result, object additionalViewData)
        {
            var builder = new HtmlContentBuilder();
            if (string.IsNullOrEmpty(result.ToString()))
            {
                return builder;
            }

            if (additionalViewData != null)
            {
                var type = additionalViewData.GetType();

                // Add CSS class
                var cssClassValue = type.GetProperty("CssClass") != null ? 
                    (string)type.GetProperty("CssClass").GetValue(additionalViewData, null) : string.Empty;

                var customTagValue = type.GetProperty("CustomTag") != null ? 
                    (string)type.GetProperty("CustomTag").GetValue(additionalViewData, null) : string.Empty;

                //If a classname was added but no custom tag we default to a div
                if (string.IsNullOrEmpty(customTagValue) && !string.IsNullOrEmpty(cssClassValue))
                {
                    customTagValue = "div";
                }

                if (!string.IsNullOrEmpty(customTagValue))
                {
                    var tagBuilder = new TagBuilder(customTagValue);
                    if (!string.IsNullOrEmpty(cssClassValue))
                    {
                        tagBuilder.AddCssClass(cssClassValue);
                    }
                    
                    // Add Anchor name
                    var anchorNameValue = type.GetProperty("AnchorName") != null ? 
                        (string)type.GetProperty("AnchorName").GetValue(additionalViewData, null) : string.Empty;
                    if (!string.IsNullOrEmpty(anchorNameValue))
                    {
                        tagBuilder.Attributes.Add("name", anchorNameValue.GetScriptSafeIdentifier());
                    }

                    // Add Anchor href
                    var anchorHrefValue = type.GetProperty("AnchorHref") != null ? 
                        (string)type.GetProperty("AnchorHref").GetValue(additionalViewData, null) : string.Empty;
                    if (!string.IsNullOrEmpty(anchorHrefValue))
                    {
                        tagBuilder.Attributes.Add("href", $"#{anchorHrefValue.GetScriptSafeIdentifier()}");
                    }

                    foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
                    {
                        if (!property.Name.Contains("CssClass")
                            && !property.Name.Contains("CustomTag")
                            && !property.Name.Contains("AnchorName")
                            && !property.Name.Contains("AnchorHref"))
                        {
                            if (!string.IsNullOrEmpty((string)property.GetValue(additionalViewData, null)))
                            {
                                tagBuilder.MergeAttribute(property.Name, (string)property.GetValue(additionalViewData, null), true);
                            }
                        }
                    }

                    tagBuilder.InnerHtml.AppendHtml(result);
                    return builder.AppendHtml(tagBuilder.RenderStartTag())
                        .AppendHtml(tagBuilder.RenderBody())
                        .AppendHtml(tagBuilder.RenderEndTag()); 
                }
            }
            
            return result;
        }

        public static IHtmlContent CustomPropertyFor<TModel>(this IHtmlHelper<TModel> html, Expression<Func<TModel, XhtmlString>> expression, object additionalViewData = null)
        {
            var result = html.PropertyFor(expression, additionalViewData);
            return result.FormatWithAdditionalViewData(additionalViewData);
        }

        public static IHtmlContent CustomPropertyFor<TModel>(this IHtmlHelper<TModel> html, Expression<Func<TModel, string>> expression, object additionalViewData = null)
        {
            var result = html.PropertyFor(expression, additionalViewData);
            return result.FormatWithAdditionalViewData(additionalViewData);
        }

        public static IHtmlContent RadiobuttonListFor<TModel>(this IHtmlHelper<TModel> html, string labelText, string elementName, List<SelectListItem> selectListItems, List<SelectItem> selectItems)
        {
            var radioButtonFormat = "<div class=\"radiobuttonlist-item{5}\"><label for=\"{0}\" aria-controls=\"radiobuttonlist-{1}\" class=\"js-close\"><input type=\"radio\" id=\"{0}\" name=\"{1}\" value=\"{2}\" class=\"js-radiobutton-input\"{3} />{4}</label></div>";
            var isChecked = " checked=\"checked\"";
            var isCheckedClass = " is-checked";

            if (selectListItems != null || selectItems != null)
            {
                var sb = new StringBuilder();
                var i = 0;

                sb.AppendFormat("<fieldset class=\"radiobuttonlist js-radiobuttonlist\" data-name=\"{0}\">", elementName);
                sb.AppendFormat("<legend class=\"js-togglemanager js-radiobuttonlist-legend radiobuttonlist-legend\" aria-controls=\"radiobuttonlist-{0}\" tabindex=\"0\" role=\"button\" aria-expanded=\"false\" data-extrabehavior=\"closeonbodyclick closesimilar\">{1}</legend>", elementName, labelText);
                sb.AppendFormat("<div class=\"radiobuttonlist-listcontainer no-js\" id=\"radiobuttonlist-{0}\">", elementName);
                if (selectListItems != null)
                {
                    foreach (var item in selectListItems)
                    {
                        if (!string.IsNullOrEmpty(item.Value))
                        {
                            var id = elementName + i.ToString();

                            sb.AppendFormat(radioButtonFormat, id, elementName, item.Value, (item.Selected ? isChecked : string.Empty), item.Text, (item.Selected ? isCheckedClass : string.Empty));
                            i++;
                        }
                    }
                }

                if (selectItems != null)
                {
                    i = 0;
                    foreach (var item in selectItems)
                    {
                        if (!string.IsNullOrEmpty(item.Value.ToString()))
                        {

                            var id = elementName + i.ToString();
                            //Disabled the possibility for having a prechecked option in this kind of list used by episerver forms
                            sb.AppendFormat(radioButtonFormat, id, elementName, item.Value, (false ? isChecked : string.Empty), item.Text, (false ? isCheckedClass : string.Empty));
                            i++;
                        }
                    }
                }
                sb.Append("</div>");
                sb.Append("</fieldset>");
                return new HtmlContentBuilder().AppendHtml(sb.ToString());
            }
            return new HtmlContentBuilder();
        }

        public static IHtmlContent RadiobuttonListFor<TModel>(this IHtmlHelper<TModel> html, string labelText, string elementName, List<SelectListItem> selectListItems)
        {
            return RadiobuttonListFor(html, labelText, elementName, selectListItems, null);
        }

        public static IHtmlContent RadiobuttonListFor<TModel>(this IHtmlHelper<TModel> html, string labelText, string elementName, List<SelectItem> selectItems)
        {
            return RadiobuttonListFor(html, labelText, elementName, null, selectItems);
        }

        public static IHtmlContent RadiobuttonListFor<TModel>(this IHtmlHelper<TModel> html, Expression<Func<TModel, string>> expression, IEnumerable<SelectListItem> selectList)
        {
            if (selectList != null)
            {
                var expr = (MemberExpression)expression.Body;
                string name = expr.Member.Name;
                return RadiobuttonListFor(html, name, name, selectList.ToList(), null);
            }
            return null;
        }

        public static IHtmlContent RadiobuttonListFor<TModel>(this IHtmlHelper<TModel> html, Expression<Func<TModel, string>> expression, string labelText, IEnumerable<SelectListItem> selectList)
        {
            if (selectList != null)
            {
                var expr = (MemberExpression)expression.Body;
                string name = expr.Member.Name;
                return RadiobuttonListFor(html, labelText, name, selectList.ToList(), null);
            }
            return null;
        }

        public static IHtmlContent Linked(this IHtmlHelper htmlHelper, string linkText, string tagType, Url link = null, string cssClass = null, string linkTarget = null)
        {
            return htmlHelper.Linked(linkText, tagType, link?.ToString(), cssClass, linkTarget);
        }

        public static IHtmlContent ShowOnlyTitle(this IHtmlHelper htmlHelper, string linkText, string tagType, Url link = null, string cssClass = null, string linkTarget = null)
        {
            return htmlHelper.ShowOnlyTitle(linkText, tagType, link?.ToString(), cssClass, linkTarget);
        }

        public static IHtmlContent Linked(this IHtmlHelper htmlHelper, string linkText, string tagType, string linkHref = null, string cssClass = null, string linkTarget = null)
        {
            return ConstructLink(linkText, tagType, linkHref, cssClass, linkTarget);
        }

        public static IHtmlContent ConstructLink(string linkText, string tagType, string linkHref = null, string cssClass = null, string linkTarget = null)
        {
            var result = new HtmlContentBuilder();
            if (!string.IsNullOrEmpty(linkText) && !string.IsNullOrEmpty(linkHref))
            {
                var wrapTag = (!string.IsNullOrEmpty(tagType));
                var link = new TagBuilder("a");
                if (!string.IsNullOrEmpty(linkHref))
                {
                    link.Attributes.Add("href", linkHref);
                    if (!string.IsNullOrEmpty(linkTarget))
                    {
                        link.Attributes.Add("target", linkTarget);
                    }
                    link.InnerHtml.Append(linkText);
                    if (wrapTag == false)
                    {
                        link.AddCssClass(cssClass);
                    }

                    return result.AppendHtml(link.RenderStartTag())
                        .AppendHtml(link.RenderBody()).AppendHtml(link.RenderEndTag());
                }
                if (wrapTag)
                {
                    var tag = new TagBuilder(tagType);
                    if (!string.IsNullOrEmpty(cssClass))
                    {
                        tag.AddCssClass(cssClass);
                    }
                    if (!string.IsNullOrEmpty(linkHref))
                    {
                        tag.InnerHtml.Append(link.ToString());
                    }
                    else
                    {
                        tag.InnerHtml.Append(linkText);
                    }
                    return result.AppendHtml(tag.RenderStartTag())
                        .AppendHtml(tag.RenderBody()).AppendHtml(tag.RenderEndTag());
                }
            }
            return result;
        }

        /// <summary>
        /// Render a meta tag for given information. Render empty string if the content is null or empty.
        /// </summary>
        public static IHtmlContent MetaTag(this IHtmlHelper htmlHelper, string name, string property, string content)
        {
            if (string.IsNullOrEmpty(content) || (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(property)))
            {
                return new HtmlString(string.Empty);
            }

            var metaTag = new TagBuilder("meta");

            if (!string.IsNullOrWhiteSpace(name))
            {
                metaTag.Attributes.Add("name", name);
            }
            else
            {
                metaTag.Attributes.Add("property", property);
            }

            metaTag.Attributes.Add("content", content);

            return metaTag.RenderSelfClosingTag();
        }

        public static IHtmlContent Captcha(this IHtmlHelper helper)
        {
            var settingRepo = ServiceLocator.Current.GetInstance<ISettingRepository>();
            var siteSettings = settingRepo.SiteSettings;

            var mvcHtmlString = new TagBuilder("div")
            {
                Attributes =
                {
                    new KeyValuePair<string, string>("class", "cf-turnstile"),
                    new KeyValuePair<string, string>("data-sitekey", siteSettings.ReCaptchaPublicKey)
                }
            };

            const string captchaScript = $"<script data-cfasync='false' src='{Global.CaptchaEndpoint}' defer></script>";

            var builder = new HtmlContentBuilder();
            return builder.AppendHtml(captchaScript)
                .AppendHtml(mvcHtmlString);
        }

        public static IHtmlContent InvalidGoogleCaptchaLabel(this IHtmlHelper helper, string errorText)
        {
            var invalidCaptchaObj = helper.ViewContext.TempData["InvalidCaptcha"];

            var invalidCaptcha = invalidCaptchaObj?.ToString();
            if (string.IsNullOrWhiteSpace(invalidCaptcha)) return HtmlString.Empty;

            var buttonTag = new TagBuilder("div")
            {
                Attributes =
                {
                    new KeyValuePair<string, string>("class", "error-block-div")
                }
            };

            buttonTag.InnerHtml.Append(errorText ?? invalidCaptcha);

            return buttonTag.RenderSelfClosingTag();
        }

        public static IHtmlContent ShellPaging(
            this IHtmlHelper html,
            Pager status,
            string action,
            object routeValues)
        {
            var htmlContentBuilder = new HtmlContentBuilder();
            htmlContentBuilder.AppendHtml("<div class=\"epi-paging\">");
            foreach (var visiblePage in status.VisiblePages)
            {
                if (visiblePage.IsCurrent)
                {
                    var tagBuilder = new TagBuilder("span");
                    tagBuilder.InnerHtml.Append(visiblePage.Name);
                    htmlContentBuilder.AppendHtml(tagBuilder);
                }
                else
                {
                    var actionLink = html.ActionLink(visiblePage.Name, action, new RouteValueDictionary(routeValues)
                    {
                        {
                            "currentPageIndex",
                            visiblePage.Index
                        },
                        {
                            "pageSize",
                            status.PageSize
                        }
                    });
                    htmlContentBuilder.AppendHtml(actionLink);
                }
            }
            htmlContentBuilder.AppendHtml("</div>");
            return htmlContentBuilder;
        }
    }

    public class RowWrapper : IDisposable
    {
        private readonly TextWriter _writer;
        private readonly string _rowClass;
        private readonly string _widthClass;

        public RowWrapper(ViewContext viewContext) : this(viewContext, string.Empty, string.Empty)
        {
        }

        public RowWrapper(ViewContext viewContext, string rowClass = "", string widthClass = "")
        {
            _writer = viewContext.Writer;
            _rowClass = rowClass;
            _widthClass = widthClass;
        }

        public HtmlString RowOpen => new($"<div class='{_rowClass}'><div class='{_widthClass}'>");

        public void Dispose()
        {
            _writer.Write("</div></div>");
        }
    }
}