using System.Xml;
using System.Xml.Xsl;

namespace Lab2XmlMaui.Services;

//service for XML -> HTML transform using XSLT
public class XmlTransformService
{
    public void Transform(string xmlPath, string xslPath, string outputHtmlPath)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xslPath);

        //null -> use default 
        XmlWriterSettings settings = xslt.OutputSettings ?? new XmlWriterSettings();

        using XmlWriter writer = XmlWriter.Create(outputHtmlPath, settings);
        xslt.Transform(xmlPath, null, writer);
    }
}
