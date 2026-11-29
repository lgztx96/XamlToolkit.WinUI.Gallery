using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleNumericOption("Minimum", 0, 0, 100, 1, Title = nameof(RangeSelector.Minimum))]
[SampleNumericOption("Maximum", 100, 0, 100, 1, Title = nameof(RangeSelector.Maximum))]
[SampleNumericOption("RangeStart", 20, 0, 100, 1, Title = nameof(RangeSelector.RangeStart))]
[SampleNumericOption("RangeEnd", 80, 0, 100, 1, Title = nameof(RangeSelector.RangeEnd))]
[SampleNumericOption("StepFrequency", 1, 0.1, 10, 0.1, Title = nameof(RangeSelector.StepFrequency))]
[SampleBoolOption("IsControlEnabled", true, Title = nameof(RangeSelector.IsEnabled))]
[SampleChoiceOption("OrientationMode", "Horizontal", "Vertical", Title = nameof(RangeSelector.Orientation))]
public sealed partial class RangeSelectorExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((RangeSelectorExample)s).Bindings.StopTracking();
    }
}
