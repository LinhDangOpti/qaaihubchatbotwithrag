
namespace Ericsson.Core.WebApi.Models.RelatedContents;

/// <summary>
/// Represents detailed information about a related content item,
/// including metadata, imagery, and relevance scoring.
/// </summary>
public class RelatedContentDetailResponse
{
    /// <summary>
    /// The URL linking to the related content item.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// The headline or title of the related content item.
    /// </summary>
    public string Headline { get; set; }

    /// <summary>
    /// The unique identifier of the content item.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The published date of the content item, formatted as a string.
    /// </summary>
    public string PublishedDateString { get; set; }

    /// <summary>
    /// The HTML markup for the list image associated with the content item.
    /// </summary>
    public string ListImageMarkup { get; set; }

    /// <summary>
    /// The alternative text for the associated image, used for accessibility.
    /// </summary>
    public string ImageAltText { get; set; }

    /// <summary>
    /// The relevance score of the content item, if available.
    /// </summary>
    public double? Score { get; set; }
}
