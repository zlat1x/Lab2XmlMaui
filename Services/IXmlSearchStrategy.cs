using System.Collections.Generic;

namespace Lab2XmlMaui.Services;

public interface IXmlSearchStrategy
{
    //find elements by attribute name and value
    List<string> Search(string xmlPath, string attributeName, string attributeValue);
}
