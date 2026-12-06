using Microsoft.UI.Xaml.Controls;
using System;
using XamlToolkit.WinUI.Controls;
using WrapPanel = XamlToolkit.WinUI.Controls.WrapPanel;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleChoiceOption("Orientation", "Horizontal", "Vertical", Title = nameof(WrapPanel.Orientation))]
[SampleNumericOption("HorizontalSpacing", 8, 0, 40, 1, Title = nameof(WrapPanel.HorizontalSpacing))]
[SampleNumericOption("VerticalSpacing", 8, 0, 40, 1, Title = nameof(WrapPanel.VerticalSpacing))]
[SampleChoiceOption("StretchChildProperty", "None", "Last", Title = nameof(WrapPanel.StretchChild))]
public sealed partial class WrapPanelExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((WrapPanelExample)s).Bindings.StopTracking();
    }

    public static StretchChild ConvertStringToStretchChild(string value)
    {
        return value switch
        {
            "None" => StretchChild.None,
            "Last" => StretchChild.Last,
            _ => throw new ArgumentException($"Invalid value for StretchChild: {value}")
        };
    }
}
