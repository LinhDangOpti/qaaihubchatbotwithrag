using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using Newtonsoft.Json;

namespace Ericsson.Core.Schedulers.OrphanPagesReportJobs.Models;

public class PropertyInfo
{
    public virtual string PropertyName { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    [JsonIgnore]
    public IContent Content => ServiceLocator.Current.GetInstance<IContentRepository>()
        .Get<IContent>(ContentReference);

    public ContentReference ContentReference { get; set; }

    public string ContentString =>
        $"{Content.ContentLink.ID}-{Content.Name}-{(Content as ILocalizable)?.Language.Name ?? "noLang"} ";
}