using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Base class for strongly-typed settings objects. Concrete subclasses expose one property per
/// setting; the property name is used automatically as the storage key via
/// <see cref="CallerMemberNameAttribute"/>, so there are no magic strings.
/// </summary>
public abstract class ObservableSettings(ISettingsProvider provider) : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(T value, [CallerMemberName] string? propertyName = null)
    {

        ArgumentNullException.ThrowIfNull(propertyName, nameof(propertyName));

        if (provider.Contains(propertyName))
        {
            var currentValue = provider.Get<T>(propertyName);
            if (Equals(currentValue, value))
                return false;
        }

        provider.Set(propertyName, value);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    protected T? Get<T>([CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNull(propertyName, nameof(propertyName));
        return provider.Get<T>(propertyName);
    }

    protected T GetOrCreateDefault<T>(T defaultValue, [CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNull(propertyName, nameof(propertyName));

        if (!provider.Contains(propertyName))
        {
            Set(defaultValue, propertyName);
            return defaultValue;
        }

        return Get<T>(propertyName)!;
    }
}
