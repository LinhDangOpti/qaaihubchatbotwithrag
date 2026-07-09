using System;

namespace Ericsson.Core.Services.Interfaces.CdnImageResizers
{
    public interface ICdnUri
    {
        Uri Uri { get; }

        bool IsResizedImage();
    }
}