using System;
using System.Collections.Generic;
using Tomlyn.Serialization;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>A NuGet package a sample depends on, shown in the "Package info" flyout.</summary>
public sealed class SamplePackageInfo
{
    [TomlPropertyName("namespace")]
    public string? Namespace { get; set; }

    [TomlPropertyName("name")]
    public string? Name { get; set; }

    [TomlPropertyName("version")]
    public string? Version { get; set; }
}

/// <summary>The <c>[code]</c> table — the XAML / C# / C++ / IDL snippets shown in the source viewer.</summary>
public sealed class SampleCode
{
    [TomlPropertyName("xaml")]
    public string? Xaml { get; set; }

    [TomlPropertyName("csharp")]
    public string? CSharp { get; set; }

    [TomlPropertyName("cpp")]
    public string? Cpp { get; set; }

    [TomlPropertyName("idl")]
    public string? Idl { get; set; }

    /// <summary>Returns the non-empty sections keyed by language, for the source viewer.</summary>
    public IReadOnlyDictionary<string, string> ToSections()
    {
        var sections = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrEmpty(Xaml)) sections["xaml"] = Xaml;
        if (!string.IsNullOrEmpty(CSharp)) sections["csharp"] = CSharp;
        if (!string.IsNullOrEmpty(Cpp)) sections["cpp"] = Cpp;
        if (!string.IsNullOrEmpty(Idl)) sections["idl"] = Idl;
        return sections;
    }
}

/// <summary>Per-sample metadata parsed from a TOML file.</summary>
public sealed class SampleMetadata
{
    [TomlPropertyName("title")]
    public string? Title { get; set; }

    [TomlPropertyName("description")]
    public string? Description { get; set; }

    [TomlPropertyName("source")]
    public string? Source { get; set; }

    [TomlPropertyName("packages")]
    public List<SamplePackageInfo>? Packages { get; set; }

    [TomlPropertyName("code")]
    public SampleCode? Code { get; set; }
}
