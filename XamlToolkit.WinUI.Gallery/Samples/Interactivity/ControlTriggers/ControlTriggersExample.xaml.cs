using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using System.Windows.Input;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class ControlTriggersExample : UserControl
{
    private static readonly string[] Fruits = ["Apple", "Apricot", "Banana", "Blueberry", "Cherry"];

    public ControlTriggersExample()
    {
        ItemClickCommand = new RelayCommand<string>(item => ItemClickStatus.Text = $"ItemClick: {item}");
        ItemInvokedCommand = new RelayCommand<SampleDataType>(item => ItemInvokedStatus.Text = $"ItemInvoked: {item?.Text}");
        SuggestionChosenCommand = new RelayCommand<string>(item => SuggestionStatus.Text = $"SuggestionChosen: {item}");

        InitializeComponent();
        Unloaded += ControlTriggersExample_Unloaded;
    }

    public string[] ClickItems { get; } = ["Item 1", "Item 2", "Item 3"];

    public SampleDataType[] InvokedItems { get; } =
    [
        new() { Text = "One" },
        new() { Text = "Two" },
        new() { Text = "Three" },
    ];

    public ICommand ItemClickCommand { get; }

    public ICommand ItemInvokedCommand { get; }

    public ICommand SuggestionChosenCommand { get; }

    private void SuggestionBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        string query = sender.Text.Trim();
        sender.ItemsSource = query.Length == 0
            ? Fruits
            : Fruits.Where(fruit => fruit.StartsWith(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void ControlTriggersExample_Unloaded(object sender, RoutedEventArgs e)
    {
        Bindings?.StopTracking();
    }
}
