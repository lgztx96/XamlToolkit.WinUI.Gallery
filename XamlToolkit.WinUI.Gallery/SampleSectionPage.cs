using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using XamlToolkit.WinUI.Gallery.Controls;
using XamlToolkit.WinUI.Gallery.Samples.Controls;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Base class for sample pages whose entire body is a <see cref="Controls.SectionList"/>: a fixed
/// <see cref="SamplePageHeader"/> above a scrollable list of <see cref="SampleSection"/> blocks.
/// Owning the list here removes the near-identical per-page <c>.xaml</c> that every such page
/// used to repeat.
/// </summary>
public partial class SampleSectionPage : Page
{
    protected SampleSectionPage(SamplePageHeader header, IReadOnlyList<SampleSection> sections)
    {
        Content = new SectionList { PageHeader = header, ItemsSource = sections };
    }
}
