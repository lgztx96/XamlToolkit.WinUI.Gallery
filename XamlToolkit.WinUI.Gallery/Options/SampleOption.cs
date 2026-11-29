using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.ComponentModel;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery.Options;

/// <summary>
/// Marker interface for a rendered sample option. Concrete option types carry a typed
/// <c>Value</c> plus the UI metadata (title, range, choices) the options pane needs.
/// </summary>
public interface ISampleOption
{
    string Name { get; }

    string? Title { get; }
}

/// <summary>
/// Shared base for all sample options: holds the live <c>Value</c> (strongly typed, no boxing),
/// implements <see cref="INotifyPropertyChanged"/> so the options pane binds two-way, and forwards
/// every change to <c>onValueChanged</c> so the owning page can re-raise its own generated property
/// for the live demo. The callback reaches the page weakly: the options list is held on the native
/// side (a dependency property value and the options ListView's <c>ItemsSource</c>), where a strong
/// reference back to the page would keep the whole sample — and the tree it belongs to — alive.
/// </summary>
public abstract class SampleOption<T>(string name, T value, string? title, WeakEventListener<object, ISampleOption, string>? onValueChanged) : ObservableObject, ISampleOption
{
    private T _value = value;

    public string Name { get; } = name;

    public string? Title { get; } = title;

    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value))
            {
                return;
            }

            _value = value;
            OnPropertyChanged(nameof(Value));
            onValueChanged?.OnEvent(this, Name);
        }
    }
}

/// <summary>A <c>bool</c> option, rendered as a <c>ToggleSwitch</c>.</summary>
public sealed partial class SampleBoolOption(string name, bool value, string? title, WeakEventListener<object, ISampleOption, string>? onValueChanged) : SampleOption<bool>(name, value, title, onValueChanged)
{
}

/// <summary>A <c>double</c> option, rendered as a <c>Slider</c> or <c>NumberBox</c>.</summary>
public sealed partial class SampleNumericOption(string name, double initial, double min, double max, double step, bool showAsNumberBox, string? title, WeakEventListener<object, ISampleOption, string>? onValueChanged) : SampleOption<double>(name, initial, title, onValueChanged)
{
    public double Min { get; } = min;

    public double Max { get; } = max;

    public double Step { get; } = step;

    public bool ShowAsNumberBox { get; } = showAsNumberBox;
}

/// <summary>A <c>string</c> option, rendered as a <c>ComboBox</c>.</summary>
public sealed partial class SampleChoiceOption(string name, string initial, IReadOnlyList<string> choices, string? title, WeakEventListener<object, ISampleOption, string>? onValueChanged) : SampleOption<string>(name, initial, title, onValueChanged)
{
    public IReadOnlyList<string> Choices { get; } = (string[])choices;
}

/// <summary>A <c>string</c> option, rendered as a <c>TextBox</c>.</summary>
public sealed partial class SampleTextOption(string name, string? placeholder, string? title, WeakEventListener<object, ISampleOption, string>? onValueChanged) : SampleOption<string>(name, placeholder ?? string.Empty, title, onValueChanged)
{
    public string? Placeholder { get; } = placeholder;
}
