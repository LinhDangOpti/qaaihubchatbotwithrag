using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Ericsson.Core.Helpers
{
    public static class XmlExtensions
    {
        public static string ToXmlString<T>(this T input, Dictionary<string, string> namespaces = null)
        {
            var settings = new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true };
            using (var textWriter = new StringWriter())
            {
                using (var xmlWriter = XmlWriter.Create(textWriter, settings))
                {
                    input.ToXml(xmlWriter, namespaces);
                    return textWriter.ToString();
                }
            }
        }

        public static void ToXml<T>(this T objectToSerialize, XmlWriter writer, Dictionary<string, string> namespaces = null)
        {
            var serializer = new XmlSerializer(typeof(T));
            

            if (namespaces != null && namespaces.Keys.Any())
            {
                var xmlNamespaces = ConstructXmlNamespaces(namespaces);
                serializer.Serialize(writer, objectToSerialize, xmlNamespaces);
            }
            else
                serializer.Serialize(writer, objectToSerialize);
        }

        public static object XmlDeserializeFromString(this string objectData, Type type)
        {
            var serializer = new XmlSerializer(type);
            object result;

            using (TextReader reader = new StringReader(objectData))
            {
                result = serializer.Deserialize(reader);
            }

            return result;
        }

        private static XmlSerializerNamespaces ConstructXmlNamespaces(Dictionary<string, string> namespaces)
        {
            if (namespaces != null && namespaces.Keys.Any())
            {
                var xmlNamespaces = new XmlSerializerNamespaces();
                foreach (var key in namespaces.Keys)
                {
                    xmlNamespaces.Add(key, namespaces[key]);
                }

                return xmlNamespaces;
            }

            return null;
        }
    }
}
