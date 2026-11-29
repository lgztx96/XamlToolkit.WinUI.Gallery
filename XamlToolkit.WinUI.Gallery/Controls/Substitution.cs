using System;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// A textual substitution applied to a sample's XAML snippet. When <see cref="IsEnabled"/>,
/// the <c>$(Key)</c> placeholder is replaced with the stringified <see cref="Value"/> and the
/// code viewer re-renders; when disabled, the placeholder becomes an empty string. This mirrors
/// WinUIGallery's <c>ControlExampleSubstitution</c> and powers the "live XAML update" feature.
/// </summary>
public sealed partial class Substitution(string key, object? value = null)
{

    /// <summary>Raised whenever <see cref="Value"/> or <see cref="IsEnabled"/> changes.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>The placeholder name, matched against <c>$(Key)</c> in the snippet.</summary>
    public string Key { get; } = key;

    private object? _value = value;
    public object? Value
    {
        get => _value;
        set
        {
            _value = value;
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool _isEnabled = true;
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            _isEnabled = value;
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public string ValueAsString()
    {
        if (!IsEnabled)
        {
            return string.Empty;
        }

        return Value?.ToString() ?? string.Empty;
    }
}
