using System.Collections.Generic;
using Lab2XmlMaui.Models;

namespace Lab2XmlMaui;

public partial class ResultsPage : ContentPage
{
    public ResultsPage(IList<SearchResultRow> rows)
    {
        InitializeComponent();

        // просто прив'язуємо список до CollectionView
        ResultsCollection.ItemsSource = rows;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
