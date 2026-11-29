using Microsoft.UI.Xaml;
using System.Collections.Generic;
using XamlToolkit.WinUI.Gallery.Options;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Base type for a single block rendered inside a sample page's <see cref="Controls.SectionList"/>.
/// A page's body is an ordered list of these — markdown doc chunks interleaved with live examples.
/// </summary>
public abstract class SampleSection;

/// <summary>A markdown documentation block. Rendered as a <c>MarkdownTextBlock</c>.</summary>
public sealed class DocSection(string markdown) : SampleSection
{
    public string Markdown { get; } = markdown;
}

/// <summary>
/// A single live example block: its TOML metadata plus the example control itself.
/// Rendered as a <see cref="Controls.SampleHost"/>.
/// </summary>
public sealed class ExampleSection(string metadataSource, UIElement example) : SampleSection
{
    /// <summary>Relative path to the example's <c>.toml</c> (title / description / code).</summary>
    public string MetadataSource { get; } = metadataSource;

    /// <summary>The live example control, hosted by a <see cref="Controls.SampleHost"/>.</summary>
    public UIElement Example { get; } = example;

    public IReadOnlyList<ISampleOption>? Options { get; init; }

    private SampleMetadata? _metadata;

    /// <summary>
    /// The example's TOML, parsed once on first use. Its title and description are what the page
    /// renders around the example; <see cref="Controls.SampleHost"/> reads the same file for the
    /// code snippets.
    /// </summary>
    private SampleMetadata Metadata => _metadata ??= SampleMetadataLoader.Load(MetadataSource);

    /// <summary>The example's display title: the block's heading, and the "Go to sample" box's label.</summary>
    public string Title => Metadata.Title ?? string.Empty;

    /// <summary>The example's description as markdown, shown above the example itself.</summary>
    public string Description => Metadata.Description ?? string.Empty;

    /// <summary>
    /// Whether the block shows its own title above the description. The TOML decides: a sample with
    /// no <c>title</c> has none to show, and its description then leads the block.
    /// </summary>
    public Visibility TitleVisibility => string.IsNullOrWhiteSpace(Title) ? Visibility.Collapsed : Visibility.Visible;

    /// <summary>Whether the block shows a description at all — again the TOML decides.</summary>
    public Visibility DescriptionVisibility => string.IsNullOrWhiteSpace(Description) ? Visibility.Collapsed : Visibility.Visible;
}

/// <summary>
/// Page-level header data shown once at the top of a page: the page title and description (from
/// <c>[SamplePage]</c>), the "Source code" GitHub URL and the NuGet package list (from
/// <c>[SampleSource]</c> / <c>[SamplePackage]</c>).
/// </summary>
public sealed class SamplePageHeader(
    string title,
    string? description,
    string? source,
    IReadOnlyList<SamplePackageInfo> packages)
{
    public string Title { get; } = title;

    public string? Description { get; } = description;

    public string? Source { get; } = source;

    public IReadOnlyList<SamplePackageInfo> Packages { get; } = packages;
}
