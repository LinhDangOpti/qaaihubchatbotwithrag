using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Labs.LanguageManager.Business;
using EPiServer.Labs.LanguageManager.Service;

namespace Ericsson.Website.Initialization;

/// <summary>
/// By default, when duplicating content language version, all related data in content area will be duplicated.
/// Business users want to prevent page is duplicated. This class override default logic, that allow content is BlockData duplicated only 
/// </summary>
public class EricssonChildrenContentLoader : IChildrenContentLoader
{
    private readonly IContentLoader _contentLoader;
    private readonly ILanguageBranchManager _languageBranchManager;

    public EricssonChildrenContentLoader(
        IContentLoader contentLoader,
        ILanguageBranchManager languageBranchManager)
    {
        _contentLoader = contentLoader;
        _languageBranchManager = languageBranchManager;
    }

    public IEnumerable<ContentReference> GetChildrenContentsNeedToCopyOrTranslate(ContentReference root,
        string masterLangID, bool includeDescendents, bool includeRelatedContents)
    {
        HashSet<ContentReference> childrenList = new() { root };

        HashSet<ContentReference> relatedContentList = new();

        void GetContentToTranslateInProperties(ContentReference contentRef)
        {
            var masterContent = _languageBranchManager.GetPublishedOrCommonDraftVersion(contentRef, masterLangID);

            if (masterContent is null)
            {
                return;
            }

            void AddContentReference(ContentReference contentReference)
            {
                if (ContentReference.IsNullOrEmpty(contentReference))
                {
                    return;
                }

                var content = _languageBranchManager.GetPublishedOrCommonDraftVersion(contentReference, masterLangID);
                if (content is not null &&
                    content is ILocalizable && content.Property.Where(o => o.IsLanguageSpecific == true).Any() &&
                    content is BlockData)
                {
                    if (!childrenList.Contains(contentReference) && !relatedContentList.Contains(contentReference))
                    {
                        relatedContentList.Add(contentReference);
                        GetContentToTranslateInProperties(contentReference);
                    }
                }
            }

            void HandleXhtmlString(XhtmlString xhtmlString)
            {
                foreach (var fragment in xhtmlString?.Fragments)
                {
                    if (fragment is ContentFragment contentFragment)
                    {
                        AddContentReference(contentFragment.ContentLink);
                    }
                }
            }

            foreach (var prop in masterContent.Property)
            {
                if (!prop.IsMetaData && prop.IsLanguageSpecific && prop.Value is not null)
                {
                    // Handle ContentArea properties
                    if (prop.Value is ContentArea contentArea)
                    {
                        foreach (var item in contentArea.Items)
                        {
                            AddContentReference(item.ContentLink);
                        }
                    }

                    // Handle ContentReference properties
                    if (prop.Value is ContentReference contentReference)
                    {
                        AddContentReference(contentReference);
                    }

                    // Handle Ilist<ContentReference> properties
                    if (prop.Value is IList<ContentReference> contentReferences)
                    {
                        foreach (var _contentReference in contentReferences)
                        {
                            AddContentReference(_contentReference);
                        }
                    }

                    // Handle XhtmlString properties
                    if (prop.Value is XhtmlString xhtmlString)
                    {
                        HandleXhtmlString(xhtmlString);
                    }

                    // Handle Ilist<XhtmlString> properties
                    if (prop.Value is IList<XhtmlString> xhtmlStrings)
                    {
                        foreach (var xString in xhtmlStrings)
                        {
                            HandleXhtmlString(xString);
                        }
                    }
                }
            }
        }

        // Check if we need to include descendants content
        includeDescendents = false; // in order of customer, this options should be disabled
        if (includeDescendents)
        {
            var descendentReferences = _contentLoader.GetDescendents(root);
            foreach (var item in descendentReferences)
            {
                var _content = _languageBranchManager.GetPublishedOrCommonDraftVersion(item, masterLangID);
                if (_content is not null)
                {
                    childrenList.Add(item);
                }
            }
        }

        // Check if we need to inlcude related content
        if (includeRelatedContents)
        {
            foreach (var child in childrenList)
            {
                GetContentToTranslateInProperties(child);
            }
        }

        childrenList.Remove(root);

        return childrenList.Concat(relatedContentList);
    }
}