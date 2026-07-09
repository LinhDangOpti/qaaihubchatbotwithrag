using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.ContentProviders.PropertyDefinition;

namespace Ericsson.Core.ContentProviders.Models;

public interface INewsProviderSetting
{
    /// <summary>
    /// remove all news provider when init site
    /// </summary>
    public bool RemoveOnInit { get; set; }

    /// <summary>
    /// disable and remove all news providers
    /// </summary>
    public bool DisableProvider { get; set; }

    /// <summary>
    /// Index all cloning items when site starting
    /// </summary>
    public bool EnableIndexOnStartSite { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public bool RemoveNewsProviderIndexIgnoreVersion { get; set; }

    /// <summary>
    /// All global folder and its mapped folder of mini site
    /// </summary>
    public IList<MappingProviderProperty> ProvidersMapped { get; set; }

    /// <summary>
    /// list enable language for cloning
    /// </summary>
    public string ProviderLanguageList { get; set; }

    /// <summary>
    /// List Content types that can be cloned to mini site
    /// </summary>
    public IList<ContentReference> AvailableTypesReferences { get; set; }

    /// <summary>
    /// Content must have market tags in this list
    /// </summary>
    public IList<ContentReference> AvailableMarketsReferences { get; set; }

    /// <summary>
    /// The setting page that these setting belong to
    /// </summary>
    public int SettingId { get; }
}