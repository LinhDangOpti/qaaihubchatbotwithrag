using System.Collections.Generic;

namespace Ericsson.Core.Models.StructuredData;

public class SchemaOrganization : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;

    public override string Type => Global.StructuredDataConstants.Organization;

    public string Name { get; set; } = Global.StructuredDataConstants.Ericsson;

    public string Url { get; set; } = Global.StructuredDataConstants.PrimaryUrl;

    public string Logo { get; set; }

    public List<string> SameAs { get; set; }
}