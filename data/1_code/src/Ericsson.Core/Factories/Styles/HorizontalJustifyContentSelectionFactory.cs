using System.Collections.Generic;
using Ericsson.Core;

namespace Ericsson.Core.Factories.Styles;

public class HorizontalJustifyContentSelectionFactory : BaseStyleFactory
{
    public override Dictionary<string, string> SetupDropDown => new()
    {
        { "Left", Global.JustifyLeft },
        { "Center", Global.JustifyCenter },
        { "Right", Global.JustifyRight },
    };
}