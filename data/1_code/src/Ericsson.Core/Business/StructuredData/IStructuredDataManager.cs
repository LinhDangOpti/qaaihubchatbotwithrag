using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Business.StructuredData;

/// <summary>
/// Used as a service to work with a list data page
/// </summary>
public interface IStructuredDataManager
{
    string GetArticle(PublicContentPage currentPage);
    
    /// <summary>
    /// Get Schema.org and display in homepage
    /// </summary>
    /// <returns>Schema organization</returns>
    string GetOrganization();
    string GetBreadcrumb(PublicContentPage currentPage);
    string GetPodcast(PodcastPage currentPage);
    string GetFaq(PublicContentPage currentPage);
    string GetEvent(EventPage currentPage);
}