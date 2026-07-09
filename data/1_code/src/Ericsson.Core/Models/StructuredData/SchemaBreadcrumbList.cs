using System.Collections.Generic;

namespace Ericsson.Core.Models.StructuredData;

public class SchemaBreadcrumbList : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;

    public override string Type => Global.StructuredDataConstants.BreadcrumbList;

    public List<SchemaItemListElement> ItemListElement { get; set; }
    
}

public class SchemaItemListElement
{
    public string Type { get; set; } = "ListItem";

    public int Position { get; set; }

    public string Name { get; set; }

    public string Item { get; set; }
}