using Microsoft.Windows.Storage;
using System;
using System.Collections.Frozen;
using System.Text.Json;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Persists settings in an <see cref="ApplicationDataContainer"/>. Simple values are stored
/// directly; complex values are serialized to JSON using a source-generated
/// <see cref="SettingsJsonContext"/> so the whole thing stays AOT/trimming-safe.
/// </summary>
public sealed class ApplicationDataSettingsProvider(ApplicationDataContainer container) : ISettingsProvider
{
    private readonly ApplicationDataContainer container = container ?? throw new ArgumentNullException(nameof(container));

    public bool Contains(string key) => container.Values.ContainsKey(key);

    public object? Get(string key) => container.Values.TryGetValue(key, out var value) ? value : null;

    public void Set(string key, object value) => container.Values[key] = value;

    public T? Get<T>(string key)
    {
        if (!container.Values.TryGetValue(key, out var value))
            return default;

        if (value is T t)
            return t;

        if (value is string str && !IsSimpleType(typeof(T)))
        {
            try
            {
                var typeInfo = SettingsJsonContext.Default.GetTypeInfo(typeof(T))!;
                return (T?)JsonSerializer.Deserialize(str, typeInfo);
            }
            catch (Exception)
            {
                HandleCorruptedKey(key);
                return default;
            }
        }

        return (T)Convert.ChangeType(value, typeof(T));
    }

    public void Set<T>(string key, T value)
    {
        object storedValue = IsSimpleType(typeof(T))
            ? value!
            : JsonSerializer.Serialize(value, SettingsJsonContext.Default.GetTypeInfo(typeof(T))!);

        container.Values[key] = storedValue;
    }

    private void HandleCorruptedKey(string key)
    {
        try
        {
            container.Values.Remove(key);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to remove corrupted key '{key}': {ex}");
        }
    }

    private static readonly FrozenSet<Type> ExtraSimpleTypes =
    [
        typeof(string),
        typeof(DateTimeOffset),
        typeof(TimeSpan),
        typeof(Guid),
        typeof(Windows.Foundation.Point),
        typeof(Windows.Foundation.Size),
        typeof(Windows.Foundation.Rect),
    ];

    private static bool IsSimpleType(Type type)
    {
        return type.IsPrimitive || ExtraSimpleTypes.Contains(type);
    }
}
