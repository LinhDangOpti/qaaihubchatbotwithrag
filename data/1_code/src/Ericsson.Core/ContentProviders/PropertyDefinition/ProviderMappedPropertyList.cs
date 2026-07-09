using EPiServer.PlugIn;
using Ericsson.Core.Models.Properties.PropertyLists;

namespace Ericsson.Core.ContentProviders.PropertyDefinition;

[PropertyDefinitionTypePlugIn(GUID = "070752E0-921F-41EC-86D3-DBD92000FDD3")]
public class ProviderMappedPropertyList : PropertyListBase<MappingProviderProperty>
{

}