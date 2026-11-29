using System;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Marks the markdown documentation block rendered after the live examples on a sample page's
/// <see cref="Controls.SectionList"/>. Consumed by <c>SampleSectionsGenerator</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class SampleDocAttribute(string markdownPath) : Attribute
{
    /// <summary>Relative path to the page's markdown documentation (e.g. <c>Samples/Controls/Segmented.md</c>).</summary>
    public string MarkdownPath { get; } = markdownPath;
}

/// <summary>
/// Declares a single live example block on a sample page. Attribute order = render order.
/// <c>SampleSectionsGenerator</c> turns these into the page's <c>Sections</c> list.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class SampleExampleAttribute(string tomlPath, Type exampleType) : Attribute
{
    /// <summary>Relative path to the example's <c>.toml</c> metadata.</summary>
    public string TomlPath { get; } = tomlPath;

    /// <summary>The example control type to instantiate (a <c>UserControl</c>).</summary>
    public Type ExampleType { get; } = exampleType;
}

/// <summary>
/// Declares the "Source code" GitHub URL shown once in a sample page's header. Consumed by
/// <c>SampleSectionsGenerator</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class SampleSourceAttribute(string url) : Attribute
{
    /// <summary>URL to the component's source on GitHub.</summary>
    public string Url { get; } = url;
}

/// <summary>
/// Declares a NuGet package shown in the header's "Package info" flyout. <c>AllowMultiple</c> so a
/// sample can list more than one package. Consumed by <c>SampleSectionsGenerator</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class SamplePackageAttribute(string @namespace, string name, string version) : Attribute
{
    /// <summary>The API namespace the package exposes.</summary>
    public string Namespace { get; } = @namespace;

    /// <summary>The NuGet package id (links to <c>nuget.org/packages/&lt;Name&gt;</c>).</summary>
    public string Name { get; } = name;

    /// <summary>The package version.</summary>
    public string Version { get; } = version;
}
