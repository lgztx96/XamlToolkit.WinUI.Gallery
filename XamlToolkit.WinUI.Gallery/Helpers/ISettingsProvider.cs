namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Abstracts where a settings value is persisted so <see cref="ObservableSettings"/> doesn't
/// care about the underlying storage (local settings, roaming, in-memory, etc.).
/// </summary>
public interface ISettingsProvider
{
    bool Contains(string key);
    object? Get(string key);
    void Set(string key, object value);

    T? Get<T>(string key);
    void Set<T>(string key, T value);
}
