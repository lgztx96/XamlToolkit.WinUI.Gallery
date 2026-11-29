using Microsoft.UI.Xaml.Controls;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsWrapped", false, Title = nameof(TokenView.IsWrapped))]
[SampleChoiceOption("SelectionMode", "Single", "Multiple", Title = nameof(TokenView.SelectionMode))]
public sealed partial class TokenViewBasicExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((TokenViewBasicExample)s).Bindings.StopTracking();
    }

    public static ListViewSelectionMode ConvertStringToListViewSelectionMode(string mode) => mode switch
    {
        "Single" => ListViewSelectionMode.Single,
        "Multiple" => ListViewSelectionMode.Multiple,
        _ => throw new System.NotImplementedException(),
    };
}
