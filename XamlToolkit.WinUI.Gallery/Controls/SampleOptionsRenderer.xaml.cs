using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using XamlToolkit.WinUI.Gallery.Options;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// Renders a list of <see cref="ISampleOption"/> descriptors as editable controls (one per option),
/// driven entirely by the metadata the source generator emits. A sample page drops this into its
/// XAML as <c>&lt;controls:SampleOptionsRenderer Options="{x:Bind SampleOptions}" /&gt;</c>.
/// </summary>
public sealed partial class SampleOptionsRenderer : UserControl
{
    public SampleOptionsRenderer()
    {
        InitializeComponent();

        Unloaded += SampleOptionsRenderer_Unloaded;
    }

    private void SampleOptionsRenderer_Unloaded(object sender, RoutedEventArgs e)
    {
        Bindings?.StopTracking();
    }

    public static readonly DependencyProperty OptionsProperty = DependencyProperty.Register(
        nameof(Options), typeof(IReadOnlyList<ISampleOption>), typeof(SampleOptionsRenderer),
        new PropertyMetadata(null, OnOptionsChanged));

    public IReadOnlyList<ISampleOption> Options
    {
        get => (IReadOnlyList<ISampleOption>)GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    private static void OnOptionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleOptionsRenderer)d).OptionsList.ItemsSource = (ISampleOption[])e.NewValue;
}
