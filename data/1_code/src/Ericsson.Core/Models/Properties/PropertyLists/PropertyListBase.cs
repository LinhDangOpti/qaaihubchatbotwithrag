using EPiServer.Core;
using EPiServer.Framework.Serialization;
using EPiServer.Framework.Serialization.Internal;
using EPiServer.ServiceLocation;

namespace Ericsson.Core.Models.Properties.PropertyLists
{
	public class PropertyListBase<T> : PropertyList<T>
	{
		private readonly IObjectSerializer _objectSerializer;

		public PropertyListBase()
		{
			var objectSerializerFactory = ServiceLocator.Current.GetInstance<ObjectSerializerFactory>();
			_objectSerializer = objectSerializerFactory.GetSerializer("application/json");
		}

		protected override T ParseItem(string value)
		{
			return _objectSerializer.Deserialize<T>(value);
		}

	    
    }
}