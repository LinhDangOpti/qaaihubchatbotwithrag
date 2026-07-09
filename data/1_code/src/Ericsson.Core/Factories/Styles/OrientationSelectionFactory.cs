using System.Collections.Generic;

namespace Ericsson.Core.Factories.Styles;

public class OrientationSelectionFactory : BaseStyleFactory
{
    public override Dictionary<string, string> SetupDropDown => new()
    {
        {"--none--",""},
        { "Up", "up" },
        { "Down", "down" },
        { "Left", "left" },
        { "Right", "right" }
    };
}