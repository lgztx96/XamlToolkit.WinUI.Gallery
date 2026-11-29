using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

public sealed partial class NullableBoolExtensionExample : UserControl
{
    public NullableBoolExtensionExample()
    {
        InitializeComponent();

        ValueTrueResult.Text = Format(((NullableBoolHost)Resources["ValueTrue"]).NullableBool);
        ValueFalseResult.Text = Format(((NullableBoolHost)Resources["ValueFalse"]).NullableBool);
        ValueNullResult.Text = Format(((NullableBoolHost)Resources["ValueNull"]).NullableBool);
    }

    private static string Format(bool? value) => value is null ? "<null>" : value.Value.ToString();
}

/// <summary>Helper object exposing a nullable-bool dependency property, used to demonstrate <see cref="NullableBoolExtension"/>.</summary>
public sealed partial class NullableBoolHost : DependencyObject
{
    public static readonly DependencyProperty NullableBoolProperty = DependencyProperty.Register(
        nameof(NullableBool), typeof(bool?), typeof(NullableBoolHost), new PropertyMetadata(null));

    public bool? NullableBool
    {
        get => (bool?)GetValue(NullableBoolProperty);
        set => SetValue(NullableBoolProperty, value);
    }
}
