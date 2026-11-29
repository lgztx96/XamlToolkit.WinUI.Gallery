using System;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Base class for the sample-option attributes. Each subclass annotates a sample <c>Page</c> and
/// asks <c>SampleOptionGenerator</c> to emit a strongly-typed, observable property (for the live
/// demo to bind) plus a descriptor that the options pane renders as an editable control.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public abstract class SampleOptionAttribute(string name) : Attribute
{
    /// <summary>The name of the generated property (and the descriptor key).</summary>
    public string Name { get; } = name;

    /// <summary>Label shown above the rendered control in the options pane.</summary>
    public string? Title { get; set; }
}

/// <summary>
/// Declares a <c>bool</c> sample option, rendered as a <see cref="Microsoft.UI.Xaml.Controls.ToggleSwitch"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class SampleBoolOptionAttribute(string name, bool value = false) : SampleOptionAttribute(name)
{
    /// <summary>The initial value.</summary>
    public bool Value { get; } = value;
}

/// <summary>
/// Declares a <c>double</c> sample option, rendered as a <see cref="Microsoft.UI.Xaml.Controls.Slider"/>
/// (or a <see cref="Microsoft.UI.Xaml.Controls.NumberBox"/> when <see cref="ShowAsNumberBox"/> is set).
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class SampleNumericOptionAttribute(string name, double initial = 0, double min = 0, double max = 10, double step = 1) : SampleOptionAttribute(name)
{
    /// <summary>The initial value.</summary>
    public double Initial { get; } = initial;

    /// <summary>The minimum value.</summary>
    public double Min { get; } = min;

    /// <summary>The maximum value.</summary>
    public double Max { get; } = max;

    /// <summary>The step frequency.</summary>
    public double Step { get; } = step;

    /// <summary>Render a <c>NumberBox</c> instead of a <c>Slider</c>.</summary>
    public bool ShowAsNumberBox { get; set; }
}

/// <summary>
/// Declares a <c>string</c> sample option rendered as a <see cref="Microsoft.UI.Xaml.Controls.ComboBox"/>.
/// The first choice is the initial value.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class SampleChoiceOptionAttribute(string name, params string[] choices) : SampleOptionAttribute(name)
{
    /// <summary>The selectable values; <c>Choices[0]</c> is the initial value.</summary>
    public string[] Choices { get; } = choices;
}

/// <summary>
/// Declares a <c>string</c> sample option rendered as a <see cref="Microsoft.UI.Xaml.Controls.TextBox"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class SampleTextOptionAttribute(string name, string? placeholder = null) : SampleOptionAttribute(name)
{
    /// <summary>The placeholder text (and initial value).</summary>
    public string? Placeholder { get; } = placeholder;
}
