using System;
using System.Collections.Generic;

namespace Ericsson.Core.Models.StructuredData;

public class SchemaVideo : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.Video;

    public string Name { get; set; }

    public string Description { get; set; }

    public List<string> ThumbnailUrl { get; set; }

    public DateTime UploadDate { get; set; }

    public string Duration { get; set; }

    public string ContentUrl { get; set; }

    public string EmbedUrl { get; set; }
}