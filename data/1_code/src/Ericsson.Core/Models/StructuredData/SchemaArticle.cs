using System.Collections.Generic;

namespace Ericsson.Core.Models.StructuredData;

public class SchemaArticle : SchemaBase
{
    public SchemaArticle(string type)
    {
        Type = type;
    }

    public override string Context => Global.StructuredDataConstants.SchemaOrg;

    public override string Type { get; }

    public string Headline { get; set; }

    public List<string> Image { get; set; } = new();

    public string DatePublished { get; set; }

    public string DateModified { get; set; }

    public List<SchemaAuthor> Author { get; set; }

    public SchemaPublisher Publisher { get; set; }

    public string Description { get; set; }

    public string ArticleBody { get; set; }
}

public class SchemaAuthor
{
    public string Type { get; set; } = Global.StructuredDataConstants.Person;
    public string Name { get; set; }
    public string Url { get; set; }
}

public class SchemaPublisher
{
    public string Type { get; set; } = Global.StructuredDataConstants.Organization;
    public string Name { get; set; } = Global.StructuredDataConstants.Ericsson;
    public SchemaLogo Logo { get; set; } = new();
}

public class SchemaLogo
{
    public string Type { get; set; } = Global.StructuredDataConstants.ImageObject;

    public string Url { get; set; }
}