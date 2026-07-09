using System;

namespace Ericsson.Core.Services.Interfaces.Configuration
{
    public class SiteSettingsPageNotFoundException : Exception
    {
        public override string Message => "Unable to retrieve Site settings. Please ensure that a Site settings page is created for this site.";
    }
}
