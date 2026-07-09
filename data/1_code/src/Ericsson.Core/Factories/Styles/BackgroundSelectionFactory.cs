using System.Collections.Generic;

namespace Ericsson.Core.Factories.Styles;

public class BackgroundSelectionFactory : BaseStyleFactory
{
    public override Dictionary<string, string> SetupDropDown => new()
    {
        {"--none--",""},
        { "Brand Blue", "bg-brand-blue" },
        { "Dark Blue Gradient", "bg-blue-gradient" },
        { "Green Autumn", "bg-green-autumn" },
        { "Light Grey", "bg-light-grey" },
        { "Purpureus Soda", "bg-purpureus-soda" },
    };
}