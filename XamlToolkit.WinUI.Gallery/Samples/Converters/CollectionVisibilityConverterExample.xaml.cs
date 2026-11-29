using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

public sealed partial class CollectionVisibilityConverterExample : UserControl
{
    public ObservableCollection<string> EmptyCollection { get; } = [];

    public CollectionVisibilityConverterExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((CollectionVisibilityConverterExample)s).Bindings.StopTracking();
    }
}
