using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Ericsson.Core.Business.EditorDescriptors
{
    /// <summary>
    /// Custom collection editor to enable DefaultValue on PropertyList item.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors.CollectionEditorDescriptor{T}" />
    public class CustomCollectionEditorDescriptor<T> : CollectionEditorDescriptor<T> where T : new()
    {
        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            base.ModifyMetadata(metadata, attributes);

            metadata.ClientEditingClass = "ericsson/editors/CustomCollectionEditor";
            metadata.EditorConfiguration.Add("defaultItem", getDefaultValues((metadata.ModelType.GetGenericArguments()[0]).GetProperties()));
        }

        private Dictionary<string, object> getDefaultValues(IEnumerable<PropertyInfo> properties)
        {
            var propertyInfos = properties.ToList();
            if (!propertyInfos.Any()) { return new Dictionary<string, object>(); }

            var defaultsList = propertyInfos.Where(t => (      // first get properties that have defaultvalues
                    t.GetCustomAttributes<DefaultValueAttribute>(true).Any()
                )).ToDictionary(    // then assign property name as Dict Key and the value of
                p => p.Name,        // the DefaultValueAttribute as the Dict Value
                p => p.GetCustomAttribute<DefaultValueAttribute>(true)?.Value
            );

            return defaultsList;
        }
    }
}
