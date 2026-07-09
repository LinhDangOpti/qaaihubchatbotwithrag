using System.Collections.Generic;

namespace Ericsson.Website.Plugins.CleanupQbankMedia.Models;

public class QbankContentModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public int QbankMediaId { get; set; }
    public int QbankObjectId { get; set; }
    public string EditLink { get; set; }
    public string Url { get; set; }

    public List<QbankContentModel> ListContentRefs { get; set; }

    // public bool Disabled { get; set; }
    public List<string> PagesUrlRefs { get; set; }
}

public class ContentIdsModel
{
    public int qbankId { get; set; }
    public int blockPageId { get; set; }
}