using System.Collections.Generic;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// A category heading plus its samples, used to render the home page's grouped list.
/// </summary>
public sealed partial class SampleGroup(string Title, List<SampleInfo> Items)
{
    public string Title { get; } = Title;

    public List<SampleInfo> Items { get; } = Items;
}
