using EPiServer.Forms.Implementation;
using EPiServer.ServiceLocation;
using System;
using System.Collections.Generic;

namespace Ericsson.Website.Initialization
{
    /// <summary>
    /// Tell Forms.Core to load captcha JS resources
    /// </summary>
    [ServiceConfiguration(ServiceType = typeof(IViewModeExternalResources))]
    public class ViewModeExternalResources : IViewModeExternalResources
    {
        public IEnumerable<Tuple<string, string>> Resources =>
            new List<Tuple<string, string>>
            {
                new("script", "/ClientResources/Scripts/Forms/EricssonFormExtender.js"),
                new("script", "/ClientResources/Scripts/Forms/RecaptchaElementBlock.js"),
            };
    }
}