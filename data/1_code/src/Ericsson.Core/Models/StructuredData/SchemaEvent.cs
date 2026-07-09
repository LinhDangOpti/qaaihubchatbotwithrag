using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.StructuredData;

public class SchemaEvent : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.Event;

    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string StartDate { get; set; }
    
    public string EndDate { get; set; }

    public string EventStatus { get; set; }

    public string EventAttendanceMode { get; set; }
    
    public SchemaEventLocation Location { get; set; }

    public IList<string> Image { get; set; }
    
    public SchemaPublisher Organizer { get; set; }
}

public class SchemaEventLocation : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.Place;

    public string Name { get; set; }

    public PostalAddress Address { get; set; }
}

public class PostalAddress : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.PostalAddress;

    public string StreetAddress { get; set; }
}

public enum SchemaEventStatus
{
    EventCancelled,
    EventMovedOnline,
    EventPostponed,
    EventRescheduled,
    EventScheduled
}

public enum EventAttendanceMode
{
    Offline,
    Online,
    Hybrid
}