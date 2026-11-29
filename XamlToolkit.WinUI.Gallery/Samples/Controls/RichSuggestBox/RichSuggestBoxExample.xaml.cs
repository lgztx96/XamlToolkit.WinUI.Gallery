using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class RichSuggestBoxExample : UserControl
{
    private static readonly string[] Names =
    {
        "Ada", "Alan", "Grace", "Linus", "Margaret", "Dennis", "Barbara", "Ken",
        "Donald", "Frances", "Edsger", "John", "Radia", "Tim", "Guido", "Bjarne",
    };

    public RichSuggestBoxExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((RichSuggestBoxExample)s).Bindings?.StopTracking();
        TokenListView.ItemsSource = SuggestingBox.Tokens;

        Loaded += RichSuggestBoxSample_Loaded;
        Unloaded += RichSuggestBoxSample_Unloaded;
    }

    // The XAML wires both events once, at construction. They are re-armed on load and removed on
    // unload because a control event holds its handler strongly: a subscription that is never
    // removed keeps this sample (and the control) alive, while removing it without re-arming would
    // silently stop the suggestions after the sample is loaded a second time.
    private void RichSuggestBoxSample_Loaded(object sender, RoutedEventArgs e)
    {
        SuggestingBox.SuggestionRequested -= SuggestingBox_SuggestionRequested;
        SuggestingBox.SuggestionRequested += SuggestingBox_SuggestionRequested;
        SuggestingBox.SuggestionChosen -= SuggestingBox_SuggestionChosen;
        SuggestingBox.SuggestionChosen += SuggestingBox_SuggestionChosen;
    }

    private void RichSuggestBoxSample_Unloaded(object sender, RoutedEventArgs e)
    {
        SuggestingBox.SuggestionRequested -= SuggestingBox_SuggestionRequested;
        SuggestingBox.SuggestionChosen -= SuggestingBox_SuggestionChosen;
    }

    private void SuggestingBox_SuggestionRequested(RichSuggestBox sender, SuggestionRequestedEventArgs args)
    {
        sender.ItemsSource = Names
            .Where(n => n.Contains(args.QueryText ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void SuggestingBox_SuggestionChosen(RichSuggestBox sender, SuggestionChosenEventArgs args)
    {
        if (args.SelectedItem is string name)
        {
            args.DisplayText = name;
        }
    }
}
