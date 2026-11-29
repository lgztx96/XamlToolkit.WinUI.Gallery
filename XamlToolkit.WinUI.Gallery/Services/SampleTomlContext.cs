using Tomlyn.Serialization;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Source-generated Tomlyn context for AOT-safe (reflection-free) TOML deserialization.
/// The Tomlyn source generator (shipped in the package) fills in the static
/// <c>Default</c> instance with <c>TomlTypeInfo&lt;T&gt;</c> for each registered type.
/// </summary>
[TomlSerializable(typeof(SampleMetadata))]
[TomlSerializable(typeof(SamplePackageInfo))]
[TomlSerializable(typeof(SampleCode))]
internal partial class SampleTomlContext : TomlSerializerContext
{
}
