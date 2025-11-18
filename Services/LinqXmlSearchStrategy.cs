using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Lab2XmlMaui.Services;

// LINQ to XML search using XDocument
public class LinqXmlSearchStrategy : IXmlSearchStrategy
{
    public List<string> Search(string xmlPath, string attributeName, string attributeValue)
    {
        var results = new List<string>();

        XDocument doc = XDocument.Load(xmlPath);

        var matches = doc
            .Descendants() // all elements in document
            .Where(e => (string?)e.Attribute(attributeName) == attributeValue);

        foreach (var element in matches)
        {
            var attrs = element
                .Attributes()
                .Select(a => $"{a.Name.LocalName}=\"{a.Value}\"");

            results.Add($"{element.Name.LocalName}: {string.Join(", ", attrs)}");
        }

        return results;
    }
}
