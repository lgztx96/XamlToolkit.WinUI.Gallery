using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

/// <summary>
/// Target page for <see cref="NavigateToPageActionSample"/>. It is not itself a
/// gallery sample, so it is not annotated with <c>[SamplePage]</c>.
/// </summary>
public sealed partial class NavigatePageSample
{
    public NavigatePageSample()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ParameterText.Text = e.Parameter as string ?? "(no parameter)";
    }

    private void OnGoBackClick(object sender, RoutedEventArgs e)
    {
        if (Frame?.CanGoBack == true)
        {
            Frame.GoBack();
        }
    }
}
