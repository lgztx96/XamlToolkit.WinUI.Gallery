using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class StoreNavigationViewExample : UserControl
{
    public StoreNavigationViewExample()
    {
        InitializeComponent();
        StoreNavigation.SelectedItem = StoreNavigation.MenuItems[0];
        ShowPage("Home");
    }

    private void OnSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem { Content: string label })
        {
            ShowPage(label);
        }
    }

    private void ShowPage(string label)
    {
        if (ContentTitle is null || ContentSubtitle is null)
        {
            return;
        }

        ContentTitle.Text = label;
        ContentSubtitle.Text = $"The {label.ToLowerInvariant()} page is shown here.";
    }
}