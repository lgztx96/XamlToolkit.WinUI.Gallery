using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Gallery.Helpers;
using ColorSpectrumShape = Microsoft.UI.Xaml.Controls.ColorSpectrumShape;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("ShowAccentColors", true, Title = nameof(XamlToolkit.WinUI.Controls.ColorPicker.ShowAccentColors))]
[SampleBoolOption("IsColorPaletteVisible", true, Title = nameof(XamlToolkit.WinUI.Controls.ColorPicker.IsColorPaletteVisible))]
[SampleChoiceOption("SpectrumShape", "Box", "Ring", Title = nameof(XamlToolkit.WinUI.Controls.ColorPicker.ColorSpectrumShape))]
[SampleBoolOption("IsAlphaEnabled", false, Title = nameof(XamlToolkit.WinUI.Controls.ColorPicker.IsAlphaEnabled))]
[SampleBoolOption("IsColorSliderVisible", true, Title = nameof(XamlToolkit.WinUI.Controls.ColorPicker.IsColorSliderVisible))]
[SampleBoolOption("IsColorSpectrumVisible", true, Title = nameof(XamlToolkit.WinUI.Controls.ColorPicker.IsColorSpectrumVisible))]
public sealed partial class ColorPickerExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += ColorPickerExample_Unloaded;
    }

    private void ColorPickerExample_Unloaded(object sender, RoutedEventArgs e)
    {
        Bindings.StopTracking();
        ToolTipHelper.ClearToolTips(colorPicker);
    }

    // TODO: See https://github.com/CommunityToolkit/Labs-Windows/issues/149
    public static ColorSpectrumShape ConvertStringToColorSpectrumShape(string shape) => shape switch
    {
        "Ring" => ColorSpectrumShape.Ring,
        "Box" => ColorSpectrumShape.Box,
        _ => throw new System.NotImplementedException(),
    };
}
