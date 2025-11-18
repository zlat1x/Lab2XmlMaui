using System.Collections.Generic;
using System.Xml;

namespace Lab2XmlMaui.Services;

// SAX-style search using XmlReader
public class SaxXmlSearchStrategy : IXmlSearchStrategy
{
    public List<string> Search(string xmlPath, string attributeName, string attributeValue)
    {
        var results = new List<string>();

        var settings = new XmlReaderSettings
        {
            IgnoreComments = true,
            IgnoreWhitespace = true
        };

        using var reader = XmlReader.Create(xmlPath, settings);

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.HasAttributes)
            {
                string? value = reader.GetAttribute(attributeName);

                if (value == attributeValue)
                {
                    // Collect all attributes of this element
                    var attrs = new List<string>();

                    if (reader.MoveToFirstAttribute())
                    {
                        do
                        {
                            attrs.Add($"{reader.Name}=\"{reader.Value}\"");
                        } while (reader.MoveToNextAttribute());

                        reader.MoveToElement(); // go back to element
                    }

                    results.Add($"{reader.Name}: {string.Join(", ", attrs)}");
                }
            }
        }

        return results;
    }
}
