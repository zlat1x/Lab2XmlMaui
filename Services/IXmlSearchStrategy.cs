using System.Collections.Generic;

namespace Lab2XmlMaui.Services;

// Strategy interface
public interface IXmlSearchStrategy
{
    // Find elements by attribute name and value
    List<string> Search(string xmlPath, string attributeName, string attributeValue);
}
