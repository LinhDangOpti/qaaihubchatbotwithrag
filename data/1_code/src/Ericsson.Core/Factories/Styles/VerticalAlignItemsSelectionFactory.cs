using System.Collections.Generic;

namespace Ericsson.Core.Factories.Styles;

public class VerticalAlignItemsSelectionFactory : BaseStyleFactory
{
    public override Dictionary<string, string> SetupDropDown => new()
    {
        {"--none--",""},
        { "Start", "align-content-start" },
        { "Center", "align-content-center" },
        { "End", "align-content-end" },
    };
}