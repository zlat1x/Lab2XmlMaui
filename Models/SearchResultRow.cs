namespace Lab2XmlMaui.Models;

public class DocumentResultRow
{
    public int Index { get; set; }       //number in order
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Created { get; set; } = string.Empty;
}
