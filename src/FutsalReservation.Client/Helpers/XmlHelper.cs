using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace FutsalReservationClient.Helpers
{
    public static class XmlHelper
    {
        public static string Serialize<T>(T obj)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using (var sw = new StringWriter())
                {
                    serializer.Serialize(sw, obj);
                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                throw;
            }
        }

        public static T Deserialize<T>(string xml)
        {
            xml = CleanXml(xml); 
            var serializer = new XmlSerializer(typeof(T));
            using (var sr = new StringReader(xml))
            {
                return (T)serializer.Deserialize(sr);
            }
        }

             public static List<T> DeserializeList<T>(string xml, string rootName = null)
        {
            if (string.IsNullOrWhiteSpace(xml)) return new List<T>();

            xml = CleanXml(xml);

            try
            {
                var settings = new System.Xml.XmlReaderSettings
                {
                    IgnoreComments = true,
                    IgnoreWhitespace = true
                };

                XmlSerializer serializer;
                if (!string.IsNullOrEmpty(rootName))
                {
                    serializer = new XmlSerializer(typeof(List<T>), new XmlRootAttribute(rootName));
                }
                else
                {
                    serializer = new XmlSerializer(typeof(List<T>));
                }

                using (var stringReader = new StringReader(xml))
                using (var xmlReader = System.Xml.XmlReader.Create(stringReader, settings))
                {
                    return (List<T>)serializer.Deserialize(xmlReader);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=== ERROR DESERIALIZE LIST ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return new List<T>();
            }
        }

        private static string CleanXml(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) return "";

            char firstChar = xml[0];
            if (firstChar == '\ufeff' || firstChar == '\ufffe' || firstChar == '\uFEFF')
            {
                xml = xml.Substring(1);
            }

            int startIndex = xml.IndexOf('<');
            if (startIndex > 0)
            {
                xml = xml.Substring(startIndex);
            }

            return xml.Trim();
        }
    }
}