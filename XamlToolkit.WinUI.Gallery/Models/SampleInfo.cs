using Microsoft.UI.Xaml.Controls;
using System;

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

    /// <summary>URI (e.g. <c>ms-appx:///Assets/Icons/Name.svg</c>) to the sample's home-page card icon.</summary>
    public string Icon { get; set; } = icon;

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

    /// <summary>URI (e.g. <c>ms-appx:///Assets/Icons/Name.svg</c>) to the sample's home-page card icon.</summary>
    public string? Icon { get; set; }
}
