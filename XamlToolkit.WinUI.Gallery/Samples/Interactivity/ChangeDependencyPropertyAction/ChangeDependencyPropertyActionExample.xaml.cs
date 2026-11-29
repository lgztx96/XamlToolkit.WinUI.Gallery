using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using XamlToolkit.WinUI.Interactivity;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

public sealed partial class ChangeDependencyPropertyActionExample : UserControl
{
    public ChangeDependencyPropertyActionExample()
    {
        InitializeComponent();
    }

    private void OnChangeFillClick(object sender, RoutedEventArgs e)
    {
        var action = new ChangeDependencyPropertyAction
        {
            Property = Rectangle.FillProperty,
            TargetObject = DemoRect,
            Value = new SolidColorBrush(Colors.Orange),
        };

        action.Execute(DemoRect, null);
    }
}
