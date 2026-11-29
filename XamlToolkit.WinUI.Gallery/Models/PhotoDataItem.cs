namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// A photo item used by the connected animations sample: a title plus a thumbnail URI.
/// </summary>
public sealed class PhotoDataItem
{
    public string Title { get; set; } = string.Empty;

    public string Thumbnail { get; set; } = string.Empty;

    public override string ToString() => Title;
}
