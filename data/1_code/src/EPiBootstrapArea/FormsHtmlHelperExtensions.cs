using EPiServer.Core;
using EPiServer.Data.Entity;
using EPiServer.Forms.Core;
using EPiServer.Forms.Core.Models;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.ServiceLocation;
using EPiServer.Web.Mvc.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using Advanced.CMS.ExternalReviews;

namespace EPiBootstrapArea.Forms
{
    public static class FormsHtmlHelperExtensions
    {
        public static void RenderFormElements(this IHtmlHelper html, int currentStepIndex, IEnumerable<IFormElement> elements, FormContainerBlock model)
        {
            var renderer =
                ServiceLocator.Current.GetInstance<ContentAreaRenderer>() as BootstrapAwareContentAreaRenderer ??
                throw new InvalidOperationException("Registered `ContentAreaRenderer` in IoC is not of type `BootstrapAwareContentAreaRenderer`. Verify that you have correct renderer registered.");

            Func<ContentReference, ContentReference, bool> contentLinkComparer = 
                ServiceLocator.Current.GetInstance<ExternalReviewState>()?.IsInExternalReviewContext ==true
                ? (areaItem, element) => areaItem.CompareToIgnoreWorkID(element)
                : (areaItem, element) => areaItem.Equals(element);

            foreach (var element in elements)
            {

                var areaItem = model.ElementsArea.Items.FirstOrDefault(i => contentLinkComparer(i.ContentLink, element.SourceContent.ContentLink));

                if (areaItem != null)
                {
                    var cssClasses = renderer.GetItemCssClass(html, areaItem);
                    html.ViewContext.Writer.Write($"<div class=\"{cssClasses}\">");
                }

                var sourceContent = element.SourceContent;
                if(sourceContent != null && !sourceContent.IsDeleted)
                {
                    if(sourceContent is ISubmissionAwareElement)
                    {
                        var contentData = (sourceContent as IReadOnly).CreateWritableClone() as IContent;
                        (contentData as ISubmissionAwareElement).FormSubmissionId = (string) html.ViewBag.FormSubmissionId;
                        html.RenderContentData(contentData, false);
                    }
                    else
                    {
                        html.RenderContentData(sourceContent, false);
                    }
                }

                if(areaItem != null)
                    html.ViewContext.Writer.Write("</div>");
            }
        }
    }
}
