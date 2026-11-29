using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

public sealed partial class SwitchPresenterTemplateExample : UserControl
{
    public SwitchPresenterTemplateExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((SwitchPresenterTemplateExample)s).Bindings.StopTracking();
    }
}

/// <summary>Data model fed into the <see cref="SwitchPresenter"/>'s <c>ContentTemplate</c>.</summary>
public sealed class TemplateInformation
{
    public string? Header { get; set; }

    public string? Regex { get; set; }

    public string? PlaceholderText { get; set; }
}
