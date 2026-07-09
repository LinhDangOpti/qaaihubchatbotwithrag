using System.Collections.Generic;
using System.Linq;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.ContentRef;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Helpers;

public static class ContentTypeHelpers
{
    private static IContentModelUsage ContentModelUsage => ServiceLocator.Current.GetInstance<IContentModelUsage>();
    
    /// <summary>
    /// Get content reference for each language in order to get content easily
    /// </summary>
    /// <param name="contentTypes"></param>
    /// <returns>List of contentRefs with language</returns>
    public static IList<ContentRefGroupByLang> GetContentRefGroupByLang(IList<ContentType> contentTypes)
    {
        var result = new List<ContentUsage>();
        foreach (var contentType in contentTypes)
        {
            result.AddRange(ContentModelUsage.ListContentOfContentType(contentType));
        }

        return result.GroupBy(usage => usage.LanguageBranch).Select(group => new ContentRefGroupByLang()
            {
                Language = group.Key.ToString(),
                ContentReferences = group.DistinctBy(contentUsage => contentUsage.ContentLink.ID)
                    .Select(contentUsage => contentUsage.ContentLink.ToReferenceWithoutVersion()).ToList()
            })
            .ToList();
    }
    
    public static IList<ContentType> GetQBankKalturaContentTypes()
    {
        var contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
        
        var results = contentTypeRepository.List()
            .Where(c => typeof(IHasQBankKalturaPicker).IsAssignableFrom(c.ModelType))
            .ToList();

        return results;
    }
}