using Ericsson.Core.Business.Rendering;
using Ericsson.Core.Business;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.ViewModels.Pages;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System;
using System.Globalization;
using System.Net;
using EPiServer;
using EPiServer.Core;
using Ericsson.Core;
using Ericsson.Core.Helpers;

namespace Ericsson.Website.Controllers.Pages;

public class EventPageController : PublicPageControllerBase<EventPage>
{
    private readonly IContentLoader _contentLoader;

    public EventPageController(IContentLoader contentLoader)
    {
        _contentLoader = contentLoader;
    }

    [CacheControlFilter]
    public ActionResult Index(EventPage currentPage)
    {
        var model = new PageViewModel<EventPage>(currentPage);

        return View($"{TemplateCoordinator.PagesFolder}{currentPage.PageTypeName}.cshtml", model);
    }

    [CacheControlFilter]
    [Route($"{Global.DownloadEventCalendarUrl}/{{id:int}}")]
    public ActionResult DownloadToCalendar(int id)
    {
        if (id <= 0 || !_contentLoader.TryGetPublishedContent(new ContentReference(id), out EventPage eventPage))
        {
            Response.StatusCode = (int)HttpStatusCode.NotFound;
            return new EmptyResult();
        }

        var title = !string.IsNullOrEmpty(eventPage.ListHeading) ? eventPage.ListHeading : 
            !string.IsNullOrEmpty(eventPage.Heading) ? eventPage.Heading : 
            eventPage.PageName;

        var description = string.IsNullOrEmpty(eventPage.Preamble) ? eventPage.MainBody?.ToString() : StringHelpers.StripHTML(eventPage.Preamble);

        StringBuilder sb = new StringBuilder();
        const string dateFormat = "yyyyMMddTHHmmssZ";
        string now = DateTime.Now.ToUniversalTime().ToString(dateFormat);
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");

        string dtStart = Convert.ToDateTime(eventPage.EventStartTime).ToString(dateFormat), 
            dtEnd = Convert.ToDateTime(eventPage.EventEndTime).ToString(dateFormat);

        try
        {
            if (!string.IsNullOrEmpty(eventPage.TimeZone))
            {
                var timezoneInfo = TimeZoneInfo.FindSystemTimeZoneById(eventPage.TimeZone);

                dtStart = TimeZoneInfo.ConvertTimeToUtc(DateTime.Parse(eventPage.EventStartTime, CultureInfo.InvariantCulture), timezoneInfo)
                    .ToString(dateFormat);

                dtEnd = TimeZoneInfo.ConvertTimeToUtc(DateTime.Parse(eventPage.EventEndTime, CultureInfo.InvariantCulture), timezoneInfo)
                    .ToString(dateFormat);
            }
        }
        catch (Exception e)
        {
            // ignored
        }

        sb.AppendLine("BEGIN:VEVENT");
        sb.AppendLine("SUMMARY:" + title);
        sb.AppendLine("DTSTART:" + dtStart);
        sb.AppendLine("DTEND:" + dtEnd);
        sb.AppendLine("DTSTAMP:" + now);
        sb.AppendLine("UID:" + Guid.NewGuid());
        sb.AppendLine("CREATED:" + now);
        sb.AppendLine("X-ALT-DESC;FMTTYPE=text/html:" + description);
        sb.AppendLine("LAST-MODIFIED:" + eventPage.Changed);
        sb.AppendLine("LOCATION:" + eventPage.EventLocation);
        sb.AppendLine("STATUS:CONFIRMED");
        sb.AppendLine("END:VEVENT");
        sb.AppendLine("END:VCALENDAR");

        byte[] calendarBytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(calendarBytes, "text/calendar", $"{eventPage.PageName.ToLower().Replace(" ", "-")}.ics");
    }
}