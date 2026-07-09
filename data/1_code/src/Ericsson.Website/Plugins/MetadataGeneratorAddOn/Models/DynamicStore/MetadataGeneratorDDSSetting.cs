using EPiServer.Data;
using EPiServer.Data.Dynamic;
using System.Collections.Generic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;

[EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
public class MetadataGeneratorDDSSetting : MetadataSettingModel
{
    public Identity Id { get; set; }
}

[EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
public class MetadataGeneratorMigratedDDSSetting
{
    public Identity Id { get; set; }
    public IList<int> MigratedTypes { get; set; }
}