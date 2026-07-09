namespace Ericsson.Core.Models.StructuredData;

public class SchemaPodcastEpisode : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.PodcastEpisode;
    public string Url { get; set; }
    public string Name { get; set; }
    public string DatePublished { get; set; }
    public string DateModified { get; set; }
    public string TimeRequired { get; set; }
    public string Description { get; set; }

    public SchemaMedia AssociatedMedia { get; set; }
    public SchemaWorkSeries PartOfSeries { get; set; }
}

public class SchemaMedia : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.MediaObject;
    public string ContentUrl { get; set; }
}

public class SchemaWorkSeries : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.PodcastSeries;
    public string Name { get; set; }
    public string Url { get; set; }
}