using System.Collections.Generic;

namespace Ericsson.Core.Factories.Styles;

public class TextColorSelectionFactory : BaseStyleFactory
{
    public override Dictionary<string, string> SetupDropDown => new()
    {
        {"--none--",""},
        { "Light Grey", "bg-light-grey" },
    };
}