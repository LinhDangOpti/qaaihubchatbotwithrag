using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Core;
using EPiServer.DataAccess;
using Ericsson.Core.Models.Apis.Contents;

namespace Ericsson.Core.Services.UpdateContentServices;

public interface IUpdateContentService
{
    public Task<PropertiesUpdateResult> SaveContentPropertiesThoughApiAsync(ContentReference contentReference,
        IDictionary<string, string> properties, SaveAction saveAction = SaveAction.Patch, bool keepModifiedDate = false,
        CancellationToken cancellationToken = default, [CallerMemberName] string functionCaller = "",
        [CallerFilePath] string fileCaller = "");

    public TokenGenerator GetOrGenerateToken();
}