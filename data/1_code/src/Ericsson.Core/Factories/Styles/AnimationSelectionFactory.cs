using System.Collections.Generic;

namespace Ericsson.Core.Factories.Styles
{
    public class AnimationSelectionFactory : BaseStyleFactory
    {
        public const string BaseAnimate = "strtl-animate";

        public override Dictionary<string, string> SetupDropDown => new()
        {
            {"--none--",""},
            { "Fade in", $"{BaseAnimate}" }
        };
    }
}
