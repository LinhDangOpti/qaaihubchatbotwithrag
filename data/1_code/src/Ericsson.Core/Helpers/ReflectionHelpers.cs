using Ericsson.Core.Models.Pages.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// This class contains helper methods for Reflection operation (method, property, type ...).
    /// </summary>
    public class ReflectionHelpers
    {
        /// <summary>
        /// Gets the property value by the specified property name from a generic object of type T.
        /// </summary>
        /// <param name="genericType">Type of the generic object</param>
        /// <param name="genericObject">The generic object.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns></returns>
        public static object GetGenericObjectPropertyValue(Type genericType, object genericObject, string propertyName)
        {
            var t = genericObject.GetType();

            if (t.IsGenericType)
            {
                if (t.GetGenericTypeDefinition() == genericType) //check the object is our type
                {
                    //Get the property value
                    return t.GetProperty(propertyName)?.GetValue(genericObject, null);
                }
            }

            return null;
        }

        /// <summary>
        /// Casts the generic list page to a specified list of type T.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="genericList">The generic list.</param>
        /// <returns></returns>
        public static List<T> CastGenericListPage<T>(object genericList) where T : SitePageData
        {
            if (genericList is IEnumerable<object> enumerable)
            {
                return enumerable.Cast<T>().ToList();
            }

            return null;
        }

    }
}
