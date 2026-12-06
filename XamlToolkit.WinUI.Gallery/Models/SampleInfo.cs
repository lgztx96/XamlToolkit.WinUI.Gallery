using Microsoft.UI.Xaml.Controls;
using System;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Metadata describing a single gallery sample page. Populated entirely by the
/// source generator (see <see cref="SampleRegistry"/>), so it never needs to be
/// discovered via reflection at runtime.
/// </summary>
public sealed partial class SampleInfo(
    string title,
    string category,
    string description,
    string apiNamespace,
    int order,
    string icon,
    Type pageType,
    Func<Page> factory)
{
    public string Title { get; set; } = title;

    public string Category { get; set; } = category;

    public string Description { get; set; } = description;

    public string ApiNamespace { get; set; } = apiNamespace;

    public int Order { get; set; } = order;

    /// <summary>
    /// Icon for the sample's home-page card and navigation item. Accepts a raster image URI
    /// (e.g. <c>ms-appx:///Assets/Icons/Name.png</c>, generated from the matching SVG source)
    /// or a Segoe Fluent Icons glyph string such as <c>"\uE8F1"</c>. Glyphs use no image
    /// resources and are the cheapest option.
    /// </summary>
    public string Icon { get; set; } = icon;

    /// <summary>
    /// Icon element rendered by the home-page card. A fresh element is created for each
    /// card, while the underlying SVG image source is shared by <see cref="SampleIconFactory"/>.
    /// </summary>
    public IconElement IconElement => SampleIconFactory.CreateIconElement(Icon);

    public Type PageType { get; set; } = pageType;

    public Func<Page> Factory { get; set; } = factory;
}

/// <summary>
/// Annotates a <see cref="Page"/> so the source generator can register it as a
/// gallery sample. The first four positional arguments are the title, category,
/// description and API namespace shown in the shell and page header.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class SamplePageAttribute(
    string title,
    string category,
    string description,
    string apiNamespace) : Attribute
{
    public string Title { get; } = title;

    public string Category { get; } = category;

    public string Description { get; } = description;

    public string ApiNamespace { get; } = apiNamespace;

    /// <summary>Controls the sort order within a category (lower first).</summary>
    public int Order { get; set; }

    /// <summary>
    /// Icon for the sample's home-page card and navigation item. Accepts a raster image URI
    /// (e.g. <c>ms-appx:///Assets/Icons/Name.png</c>, generated from the matching SVG source)
    /// or a Segoe Fluent Icons glyph string such as <c>"\uE8F1"</c>. Glyphs use no image
    /// resources and are the cheapest option.
    /// </summary>
    public string? Icon { get; set; }
}
