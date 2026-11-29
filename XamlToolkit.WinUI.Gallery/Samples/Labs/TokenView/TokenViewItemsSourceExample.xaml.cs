using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("CanRemoveTokens", false, Title = nameof(TokenView.CanRemoveTokens))]
public sealed partial class TokenViewItemsSourceExample : UserControl
{
    public ObservableCollection<TokenItemModel> MyDataSet { get; } = new()
    {
        new() { Name = "Item 1" },
        new() { Name = "Item 2" },
        new() { Name = "Item 3" },
        new() { Name = "Item 4" },
        new() { Name = "Item 5" },
        new() { Name = "Item 6" },
        new() { Name = "Item 7" },
        new() { Name = "Item 8" },
        new() { Name = "Item 9" },
        new() { Name = "Item 10" },
        new() { Name = "Item 11" },
        new() { Name = "Item 12" },
    };

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TokenViewItemsSourceExample)s).Bindings.StopTracking();
        Loaded += TokenViewItemsSourceExample_Loaded;
        Unloaded += TokenViewItemsSourceExample_Unloaded;
        UpdateSelectedText();
    }

    // The XAML wires SelectionChanged once, at construction, and a subscription left on a toolkit
    // control keeps this sample (and the control) alive. Remove it on unload and re-arm on load, since
    // the sample instance is reused when the page is visited again; the pre-removal also keeps it
    // idempotent.
    private void TokenViewItemsSourceExample_Loaded(object sender, RoutedEventArgs e)
    {
        TokenView.SelectionChanged -= TokenView_SelectionChanged;
        TokenView.SelectionChanged += TokenView_SelectionChanged;
    }

    private void TokenViewItemsSourceExample_Unloaded(object sender, RoutedEventArgs e)
    {
        TokenView.SelectionChanged -= TokenView_SelectionChanged;
    }

    private void TokenView_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateSelectedText();

    private void UpdateSelectedText()
    {
        SelectedText.Text = TokenView.SelectedItem is TokenItemModel item
            ? $"Selected: {item.Name}"
            : "Selected: None";
    }
}

public class TokenItemModel
{
    public string? Name { get; set; }
}
