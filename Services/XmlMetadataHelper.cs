using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Lab2XmlMaui.Services;

// Helper methods to inspect XML attributes
public static class XmlMetadataHelper
{
    public static List<string> GetAttributeNames(string xmlPath)
    {
        XDocument doc = XDocument.Load(xmlPath);

        return doc.Root!
            .Elements()            // <document> elements
            .SelectMany(e => e.Attributes())
            .Select(a => a.Name.LocalName)
            .Distinct()
            .OrderBy(n => n)
            .ToList();
    }

    public static List<string> GetAttributeValues(string xmlPath, string attributeName)
    {
        XDocument doc = XDocument.Load(xmlPath);

        return doc.Root!
            .Elements()
            .Select(e => e.Attribute(attributeName)?.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct()
            .OrderBy(v => v)
            .ToList()!;
    }
}
