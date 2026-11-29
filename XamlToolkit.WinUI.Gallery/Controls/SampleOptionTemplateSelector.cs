using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Gallery.Options;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// Maps each <see cref="ISampleOption"/> to the <see cref="DataTemplate"/> that renders its matching
/// control (ToggleSwitch / ComboBox / Slider / NumberBox / TextBox). Type pattern matching only — no
/// reflection — so it is AOT / trimming safe.
/// </summary>
public sealed partial class SampleOptionTemplateSelector : DataTemplateSelector
{
    public DataTemplate? BoolOptionTemplate { get; set; }

    public DataTemplate? ChoiceOptionTemplate { get; set; }

    public DataTemplate? SliderOptionTemplate { get; set; }

    public DataTemplate? NumberBoxOptionTemplate { get; set; }

    public DataTemplate? TextOptionTemplate { get; set; }

    protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
    {
        return item switch
        {
            SampleBoolOption => BoolOptionTemplate ?? base.SelectTemplateCore(item, container),
            SampleChoiceOption => ChoiceOptionTemplate ?? base.SelectTemplateCore(item, container),
            SampleNumericOption { ShowAsNumberBox: true } => NumberBoxOptionTemplate ?? base.SelectTemplateCore(item, container),
            SampleNumericOption => SliderOptionTemplate ?? base.SelectTemplateCore(item, container),
            SampleTextOption => TextOptionTemplate ?? base.SelectTemplateCore(item, container),
            _ => base.SelectTemplateCore(item, container),
        };
    }
}
