using System.Collections.Generic;

namespace Ericsson.Core.Models.ViewModels.PageCards;

public class SessionPageCardItemModel : CardItemModel
{
    public string DateString { get; set; }
    
    public List<SpeakerModel> Speakers { get; set; }
    
    public string AuthorLabel { get; set; }
    
    public string LocationHeading { get; set; }
    
    public string EventLocation { get; set; }
    
    public string EventHostedByHeading { get; set; }
    
    public string EventHostedBy { get; set; }
}

public class SpeakerModel
{
    public string Name { get; set; }
    
    public int Id { get; set; }
}