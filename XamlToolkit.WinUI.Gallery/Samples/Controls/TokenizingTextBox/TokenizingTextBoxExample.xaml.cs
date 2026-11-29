using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[Windows.UI.Xaml.Data.Bindable]
public sealed partial class TokenizingTextBoxExample : UserControl
{
    public List<SampleDataType> Suggestions { get; } =
    [
        new() { Text = "Account", Icon = Symbol.Account },
        new() { Text = "Add friend", Icon = Symbol.AddFriend },
        new() { Text = "Attach", Icon = Symbol.Attach },
        new() { Text = "Audio", Icon = Symbol.Audio },
        new() { Text = "Calculator", Icon = Symbol.Calculator },
        new() { Text = "Calendar", Icon = Symbol.Calendar },
        new() { Text = "Camera", Icon = Symbol.Camera },
        new() { Text = "Favorite", Icon = Symbol.Favorite },
        new() { Text = "Link", Icon = Symbol.Link },
        new() { Text = "Mail", Icon = Symbol.Mail },
        new() { Text = "Map", Icon = Symbol.Map },
        new() { Text = "Phone", Icon = Symbol.Phone },
        new() { Text = "Pin", Icon = Symbol.Pin },
        new() { Text = "Send", Icon = Symbol.Send },
        new() { Text = "Tags", Icon = Symbol.Tag },
        new() { Text = "Zoom", Icon = Symbol.Zoom },
    ];

    public ObservableCollection<SampleDataType> SelectedTokens { get; set; }

    public TokenizingTextBoxExample()
    {
        InitializeComponent();
        SelectedTokens = [Suggestions[0], Suggestions[1]];
        Loaded += TokenizingTextBoxExample_Loaded;
        Unloaded += TokenizingTextBoxExample_Unloaded;
    }

    private void TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        currentEdit.Text = TokenBox.Text;
        SetSelectedTokenText();
    }

    private void SetSelectedTokenText()
    {
        selectedItemsString.Text = TokenBox.SelectedTokenText;
    }

    private void TokenItemCreating(TokenizingTextBox sender, TokenItemAddingEventArgs e)
    {
        e.Item = Suggestions.FirstOrDefault(i => i.Text.Contains(e.TokenText ?? string.Empty, StringComparison.OrdinalIgnoreCase));
        e.Item ??= new SampleDataType { Text = e.TokenText ?? string.Empty, Icon = Symbol.OutlineStar };
    }

    private void TokenBox_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is SampleDataType selectedItem)
        {
            clickedItem.Text = selectedItem.Text!;
        }
    }

    private void TokenBox_Loaded(object sender, RoutedEventArgs e)
    {
        SetSelectedTokenText();
    }

    // The XAML wires TokenBox's handlers once, at construction, and a subscription left on a toolkit
    // control keeps this sample (and the control) alive. Remove them on unload and re-arm here on load,
    // since the sample instance is reused when the page is visited again and removing without re-arming
    // would silently stop the mapping on the second visit; the pre-removal also keeps it idempotent.
    private void TokenizingTextBoxExample_Loaded(object sender, RoutedEventArgs e)
    {
        TokenBox.Loaded -= TokenBox_Loaded;
        TokenBox.Loaded += TokenBox_Loaded;
        TokenBox.ItemClick -= TokenBox_ItemClick;
        TokenBox.ItemClick += TokenBox_ItemClick;
        TokenBox.TextChanged -= TextChanged;
        TokenBox.TextChanged += TextChanged;
        TokenBox.TokenItemAdding -= TokenItemCreating;
        TokenBox.TokenItemAdding += TokenItemCreating;

        // TokenBox.Loaded is only re-armed just above, so on a revisit it may already have fired.
        SetSelectedTokenText();
    }

    private void TokenizingTextBoxExample_Unloaded(object sender, RoutedEventArgs e)
    {
        TokenBox.Loaded -= TokenBox_Loaded;
        TokenBox.ItemClick -= TokenBox_ItemClick;
        TokenBox.TextChanged -= TextChanged;
        TokenBox.TokenItemAdding -= TokenItemCreating;
        Bindings.StopTracking();
    }
}
