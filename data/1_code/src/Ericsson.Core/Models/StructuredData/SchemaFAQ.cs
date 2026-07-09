using System.Collections.Generic;

namespace Ericsson.Core.Models.StructuredData;

public class SchemaFAQ : SchemaBase
{
    public override string Context => Global.StructuredDataConstants.SchemaOrg;
    public override string Type => Global.StructuredDataConstants.FAQPage;

    public List<FAQMainEntity> MainEntity { get; set; } = new();
}

public class FAQMainEntity
{
    public string Type => Global.StructuredDataConstants.Question;

    public string Name { get; set; }

    public FAQAnswer AcceptedAnswer { get; set; }
}

public class FAQAnswer
{
    public string Type => Global.StructuredDataConstants.Answer;

    public string Text { get; set; }
}