using System.Collections.Generic;

namespace Lab2XmlMaui.Services;

// Context holding current strategy
public class XmlSearchContext
{
    private IXmlSearchStrategy _strategy;

    public XmlSearchContext(IXmlSearchStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IXmlSearchStrategy strategy)
    {
        _strategy = strategy;
    }

    public List<string> Execute(string xmlPath, string attributeName, string attributeValue)
    {
        return _strategy.Search(xmlPath, attributeName, attributeValue);
    }
}
