using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("LastChildFill", true, Title = nameof(DockPanel.LastChildFill))]
[SampleNumericOption("HorizontalSpacing", 5, 0, 40, 1, Title = nameof(DockPanel.HorizontalSpacing))]
[SampleNumericOption("VerticalSpacing", 5, 0, 40, 1, Title = nameof(DockPanel.VerticalSpacing))]
public sealed partial class DockPanelExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((DockPanelExample)s).Bindings.StopTracking();
    }
}
