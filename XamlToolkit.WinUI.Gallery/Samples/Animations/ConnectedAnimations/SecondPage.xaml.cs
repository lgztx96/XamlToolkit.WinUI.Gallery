using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Animations.ConnectedAnimations;

public sealed partial class SecondPage : Page
{
    private ObservableCollection<PhotoDataItem>? _items;

    public SecondPage()
    {
        InitializeComponent();
        Unloaded += (s, _) =>
        { 
            ((SecondPage)s).Bindings.StopTracking();
            listView.ItemClick -= ListView_ItemClick;
        };
    }

    private void ListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        Frame.Navigate(typeof(ThirdPage), e.ClickedItem, new SuppressNavigationTransitionInfo());
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        _items ??= new ObservableCollection<PhotoDataItem>
        {
            new PhotoDataItem { Title = "Big Four Summer Heat", Thumbnail = "ms-appx:///Assets/BigFourSummerHeat2.jpg" },
            new PhotoDataItem { Title = "Bison Badlands Chillin", Thumbnail = "ms-appx:///Assets/BisonBadlandsChillin2.jpg" },
            new PhotoDataItem { Title = "Columbia River Gorge", Thumbnail = "ms-appx:///Assets/ColumbiaRiverGorge.jpg" },
            new PhotoDataItem { Title = "Grand Tetons", Thumbnail = "ms-appx:///Assets/GrandTetons.jpg" },
            new PhotoDataItem { Title = "Oregon Winery Namaste", Thumbnail = "ms-appx:///Assets/OregonWineryNamaste.jpg" },
            new PhotoDataItem { Title = "Running Dog Pacific City", Thumbnail = "ms-appx:///Assets/RunningDogPacificCity.jpg" },
        };

        listView.ItemsSource = _items;
    }
}
