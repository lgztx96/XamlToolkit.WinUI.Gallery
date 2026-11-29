using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations.ConnectedAnimations;

public sealed partial class ThirdPage : Page
{
    private PhotoDataItem item = new();

    public ThirdPage()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((ThirdPage)s).Bindings.StopTracking();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        if (e.Parameter is PhotoDataItem photoItem)
        {
            item = photoItem;
        }

        base.OnNavigatedTo(e);
    }
}
