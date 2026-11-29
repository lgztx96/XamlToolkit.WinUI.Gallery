using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Triggers;

public sealed partial class IsNullOrEmptyStateTriggerExample : UserControl
{
    public IsNullOrEmptyStateTriggerExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((IsNullOrEmptyStateTriggerExample)s).Bindings.StopTracking();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (OurList != null)
        {
            OurList.Items.Add("Item");
        }
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (OurList != null)
        {
            OurList.Items.RemoveAt(0);
        }
    }
}
