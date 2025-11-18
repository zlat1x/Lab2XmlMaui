using System.Collections.Generic;
using System.Xml;

namespace Lab2XmlMaui.Services;

// DOM search using XmlDocument
public class DomXmlSearchStrategy : IXmlSearchStrategy
{
    public List<string> Search(string xmlPath, string attributeName, string attributeValue)
    {
        var results = new List<string>();

        var doc = new XmlDocument();
        doc.Load(xmlPath);

        // all elements that have this attribute
        var nodes = doc.SelectNodes($"//*[@{attributeName}]");

        if (nodes == null)
            return results;

        foreach (XmlNode node in nodes)
        {
            if (node is XmlElement element)
            {
                string value = element.GetAttribute(attributeName);
                if (value == attributeValue)
                {
                    var attrs = new List<string>();
                    foreach (XmlAttribute attr in element.Attributes)
                    {
                        attrs.Add($"{attr.Name}=\"{attr.Value}\"");
                    }

                    results.Add($"{element.Name}: {string.Join(", ", attrs)}");
                }
            }
        }

        return results;
    }
}
