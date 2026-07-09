using System;

namespace Ericsson.Core.Services.Interfaces.CdnImageResizers
{
    public class CfUri : Uri, ICdnUri
    {
        public const string _errorMessage = "Argument must be a valid absolute url.";

        public CfUri(string absoluteUrl) : base(absoluteUrl)
        {
            if (string.IsNullOrEmpty(absoluteUrl) || !IsWellFormedUriString(absoluteUrl, UriKind.Absolute))
            {
                throw new ArgumentNullException(nameof(absoluteUrl), _errorMessage);
            }
        }

        public Uri Uri { get => this; }

        public bool IsResizedImage()
        {
            return base.AbsoluteUri.Contains("/cdn-cgi/image/");
        }
    }
}
