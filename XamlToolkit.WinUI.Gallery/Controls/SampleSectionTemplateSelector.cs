using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// Maps each <see cref="SampleSection"/> to the template that renders it:
/// <see cref="DocSection"/> → markdown, <see cref="ExampleSection"/> → <see cref="SampleHost"/>.
/// Type pattern matching only — no reflection — so it is AOT / trimming safe.
/// </summary>
public sealed partial class SampleSectionTemplateSelector : DataTemplateSelector
{
    public DataTemplate? DocTemplate { get; set; }

    public DataTemplate? ExampleTemplate { get; set; }

    protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
    {
        return item switch
        {
            DocSection => DocTemplate ?? base.SelectTemplateCore(item, container),
            ExampleSection => ExampleTemplate ?? base.SelectTemplateCore(item, container),
            _ => base.SelectTemplateCore(item, container),
        };
    }
}
