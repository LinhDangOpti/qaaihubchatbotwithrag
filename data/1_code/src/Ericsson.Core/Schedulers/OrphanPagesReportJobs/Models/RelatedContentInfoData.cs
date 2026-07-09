using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.OrphanPagesReportJobs.Models;

public class RelatedContentInfoData
{
    [System.Text.Json.Serialization.JsonIgnore]
    [JsonIgnore]
    public IContent Content => ServiceLocator.Current.GetInstance<IContentRepository>()
        .Get<IContent>(ContentReference);

    public ContentReference ContentReference { get; set; }

    public string ContentString =>
        $"{Content?.ContentLink.ID}-{Content?.Name}-{(Content as ILocalizable)?.Language.Name ?? "noLang"} ";

    public bool HasPathToOtherPages => PathToPages?.Any() == true;

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public IList<PropertyInfo> PathToPages { get; set; }
}