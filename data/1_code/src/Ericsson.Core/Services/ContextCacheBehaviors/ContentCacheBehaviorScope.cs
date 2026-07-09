#nullable enable
using System;
using EPiServer.Framework;

namespace Ericsson.Core.Services.ContextCacheBehaviors;

public class ContentCacheBehaviorScope : IDisposable
{
    public const string KeepModifiedDateContextCacheKey = "PageSaveDB:PageSaved";

    private readonly object? _previousModifiedDateValue;
    private readonly bool _keepModifiedDate;

    public ContentCacheBehaviorScope(bool keepModifiedDate)
    {
        _keepModifiedDate = keepModifiedDate;
        if (_keepModifiedDate)
        {
            _previousModifiedDateValue = ContextCache.Current[KeepModifiedDateContextCacheKey];
            ContextCache.Current[KeepModifiedDateContextCacheKey] = true;
        }
    }

    public void Dispose()
    {
        if (_keepModifiedDate)
        {
            ContextCache.Current[KeepModifiedDateContextCacheKey] = _previousModifiedDateValue;
            
        }
    }
}