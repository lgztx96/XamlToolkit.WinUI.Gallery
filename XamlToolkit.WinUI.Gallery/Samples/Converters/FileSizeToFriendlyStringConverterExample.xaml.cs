using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

public sealed partial class FileSizeToFriendlyStringConverterExample : UserControl
{
    public long FileSizeInBytes { get; } = 2400000;

    public FileSizeToFriendlyStringConverterExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((FileSizeToFriendlyStringConverterExample)s).Bindings.StopTracking();
    }
}
