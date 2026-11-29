using Tomlyn;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Parses a sample's TOML metadata file into a <see cref="SampleMetadata"/>. Deserialization
/// goes through the source-generated <see cref="SampleTomlContext"/>, so no reflection runs
/// over our own types — safe under NativeAOT / trimming.
/// </summary>
public static class SampleMetadataLoader
{
    public static SampleMetadata Load(string relativePath)
    {
        var text = FileLoader.ReadText(relativePath);
        return TomlSerializer.Deserialize(text, SampleTomlContext.Default.SampleMetadata) ?? new SampleMetadata();
    }
}
