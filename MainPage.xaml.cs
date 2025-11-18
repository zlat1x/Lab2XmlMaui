using Lab2XmlMaui.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel; // для Launcher
using System.Linq;
using Lab2XmlMaui.Models;

namespace Lab2XmlMaui;

public partial class MainPage : ContentPage
{
    private string? _xmlPath;
    private string? _xslPath;

    private readonly XmlSearchContext _searchContext;
    private readonly SaxXmlSearchStrategy _saxStrategy = new();
    private readonly DomXmlSearchStrategy _domStrategy = new();
    private readonly LinqXmlSearchStrategy _linqStrategy = new();
    private readonly XmlTransformService _transformService = new();

    public MainPage()
    {
        InitializeComponent();

        _searchContext = new XmlSearchContext(_saxStrategy);

        // Fill method picker
        MethodPicker.Items.Add("SAX API");
        MethodPicker.Items.Add("DOM API");
        MethodPicker.Items.Add("LINQ to XML");
        MethodPicker.SelectedIndex = 0;
    }

    // --- UI helpers ---

    private void UpdateButtonsState()
    {
        bool hasXml = !string.IsNullOrWhiteSpace(_xmlPath);
        bool hasAttr = AttributeNamePicker.SelectedIndex >= 0 &&
                       AttributeValuePicker.SelectedIndex >= 0;
        bool hasMethod = MethodPicker.SelectedIndex >= 0;

        SearchButton.IsEnabled = hasXml && hasAttr && hasMethod;
        TransformButton.IsEnabled = hasXml && !string.IsNullOrWhiteSpace(_xslPath);
    }

    private void ClearSearchParameters()
    {
        AttributeNamePicker.ItemsSource = null;
        AttributeValuePicker.ItemsSource = null;
        AttributeNamePicker.SelectedIndex = -1;
        AttributeValuePicker.SelectedIndex = -1;
        MethodPicker.SelectedIndex = 0;
    }

    // --- Event handlers ---

    private async void OnLoadXmlClicked(object sender, EventArgs e)
    {
        var result = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Select XML file"
        });

        if (result == null)
            return;

        if (!result.FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            await DisplayAlert("Error", "Please select a .xml file.", "OK");
            return;
        }

        _xmlPath = result.FullPath;
        XmlPathLabel.Text = _xmlPath;

        try
        {
            var attributeNames = XmlMetadataHelper.GetAttributeNames(_xmlPath);

            if (attributeNames.Count == 0)
            {
                await DisplayAlert("Warning", "No attributes found in this XML file.", "OK");
            }

            AttributeNamePicker.ItemsSource = attributeNames;
            AttributeNamePicker.SelectedIndex = -1;
            AttributeValuePicker.ItemsSource = null;
            AttributeValuePicker.SelectedIndex = -1;

            OutputEditor.Text = string.Empty;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to read XML file: {ex.Message}", "OK");
        }

        UpdateButtonsState();
    }

    private async void OnLoadXslClicked(object sender, EventArgs e)
    {
        var result = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Select XSL file"
        });

        if (result == null)
            return;

        if (!result.FileName.EndsWith(".xsl", StringComparison.OrdinalIgnoreCase))
        {
            await DisplayAlert("Error", "Please select a .xsl file.", "OK");
            return;
        }

        _xslPath = result.FullPath;
        XslPathLabel.Text = _xslPath;

        UpdateButtonsState();
    }

    private async void OnAttributeNameChanged(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_xmlPath))
            return;

        if (AttributeNamePicker.SelectedItem is not string attributeName)
        {
            AttributeValuePicker.ItemsSource = null;
            AttributeValuePicker.SelectedIndex = -1;
            UpdateButtonsState();
            return;
        }

        try
        {
            var values = XmlMetadataHelper.GetAttributeValues(_xmlPath, attributeName);
            AttributeValuePicker.ItemsSource = values;
            AttributeValuePicker.SelectedIndex = values.Count > 0 ? 0 : -1;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to read attribute values: {ex.Message}", "OK");
        }

        UpdateButtonsState();
    }

    private async void OnSearchClicked(object sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(_xmlPath) ||
        AttributeNamePicker.SelectedItem is not string attributeName ||
        AttributeValuePicker.SelectedItem is not string attributeValue)
    {
        await DisplayAlert("Error", "Please load XML file and select attribute and value.", "OK");
        return;
    }

    // Choose strategy based on picker
    switch (MethodPicker.SelectedIndex)
    {
        case 0:
            _searchContext.SetStrategy(_saxStrategy);
            break;
        case 1:
            _searchContext.SetStrategy(_domStrategy);
            break;
        case 2:
            _searchContext.SetStrategy(_linqStrategy);
            break;
        default:
            _searchContext.SetStrategy(_saxStrategy);
            break;
    }

    try
    {
        var results = _searchContext.Execute(_xmlPath, attributeName, attributeValue);

        if (results.Count == 0)
        {
            OutputEditor.Text = "No elements found for given attribute value.";
            await DisplayAlert("Info", "No elements found for given attribute value.", "OK");
            return;
        }

        // Текстовий вивід внизу (як був)
        OutputEditor.Text = string.Join(Environment.NewLine, results);

        // Формуємо рядки для таблички
        var rows = results
            .Select((text, index) => new SearchResultRow
            {
                Index = index + 1,
                Text = text
            })
            .ToList();

        // ВІДКРИВАЄМО нове вікно з таблицею результатів
        await Navigation.PushModalAsync(new ResultsPage(rows));
    }
    catch (Exception ex)
    {
        await DisplayAlert("Error", $"Search failed: {ex.Message}", "OK");
    }
}

    private void OnClearClicked(object sender, EventArgs e)
{
    // Не чіпаємо ItemsSource, тільки скидаємо вибори
    AttributeNamePicker.SelectedIndex = -1;
    AttributeValuePicker.ItemsSource = null;
    AttributeValuePicker.SelectedIndex = -1;

    OutputEditor.Text = string.Empty;

    UpdateButtonsState();
}

    private async void OnTransformClicked(object sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(_xmlPath) || string.IsNullOrWhiteSpace(_xslPath))
    {
        await DisplayAlert("Error", "Please select both XML and XSL files.", "OK");
        return;
    }

    try
    {
        string? folder = Path.GetDirectoryName(_xmlPath);
        string outputPath = Path.Combine(folder ?? FileSystem.Current.AppDataDirectory,
                                         "result.html");

        _transformService.Transform(_xmlPath, _xslPath, outputPath);

        // Повідомлення, що все добре
        await DisplayAlert("Success", $"HTML file created:\n{outputPath}", "OK");

        // ВІДКРИТИ результат у браузері (дефолтна програма для .html)
        await Launcher.Default.OpenAsync(new OpenFileRequest
        {
            File = new ReadOnlyFile(outputPath)
        });
    }
    catch (Exception ex)
    {
        await DisplayAlert("Error", $"Transform failed: {ex.Message}", "OK");
    }
}

    private async void OnExitClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Exit",
            "Do you really want to close the application?",
            "Yes",
            "No");

		if (answer)
		{
			Application.Current?.Quit();
		}
    }
}
