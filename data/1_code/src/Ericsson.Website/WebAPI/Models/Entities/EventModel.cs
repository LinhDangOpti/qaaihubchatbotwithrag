namespace Ericsson.Website.WebApi.Models.Entities;

/// <summary>
/// Web API model for Event page
/// </summary>
/// <seealso cref="Ericsson.Website.WebApi.Models.Entities.ListablePageModel" />
public class EventModel : ListablePageModel
{
    public string Name { get; set; }

    public string Preamble { get; set; }

    public string StartTimeString { get; set; }

    public string Location { get; set; }

    public bool IsWebinar { get; set; }

    public string WebinarText { get; set; }
        
    public bool IsHideContentTypeTag { get; set; }

    public int ContentId { get; set; }

    public string DownloadCalendarUrl { get; set; }

    public string DownloadCalendarButtonText { get; set; }

    public string ContentTypeTagName { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="EventModel"/> class.
    /// </summary>
    public EventModel()
    {

    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EventModel"/> class base on an existing public content model.
    /// </summary>
    /// <param name="publicContentModel">The public content model.</param>
    public EventModel(PublicContentModel publicContentModel) : base(publicContentModel)
    {

    }
}