using Microsoft.UI.Xaml;
using System.Text.Json.Serialization;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Source-generated JSON context for the types persisted through
/// <see cref="ApplicationDataSettingsProvider"/>. Every non-simple type must be listed here or
/// serialization will fail under AOT/trimming.
/// </summary>
[JsonSourceGenerationOptions(WriteIndented = true, GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(SettingsHelper))]
[JsonSerializable(typeof(ElementTheme))]
[JsonSerializable(typeof(BackdropType))]
internal partial class SettingsJsonContext : JsonSerializerContext
{
}
