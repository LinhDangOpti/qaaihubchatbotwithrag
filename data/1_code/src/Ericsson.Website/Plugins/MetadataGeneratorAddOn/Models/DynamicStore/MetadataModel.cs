using System;
using EPiServer.Data;
using EPiServer.Data.Dynamic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;

[EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
public class MetadataModel
{
    public Identity Id { get; set; }
    public string Name { get; set; }
    public string ContentLink { get; set; }
    public string Language { get; set; }
    [EPiServerDataIndex]
    public DateTime ModifiedDate { get; set; }
}