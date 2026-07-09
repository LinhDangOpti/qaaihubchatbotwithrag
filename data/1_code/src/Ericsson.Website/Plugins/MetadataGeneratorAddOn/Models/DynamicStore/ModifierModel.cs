using System;
using EPiServer.Data;
using EPiServer.Data.Dynamic;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;

[EPiServerDataStore(AutomaticallyCreateStore = true, AutomaticallyRemapStore = true)]
public class ModifierModel
{
    public Identity Id { get; set; }
    public DateTime ModifyDate { get; set; }
}