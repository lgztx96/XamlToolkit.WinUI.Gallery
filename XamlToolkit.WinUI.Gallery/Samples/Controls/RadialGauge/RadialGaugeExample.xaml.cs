using Microsoft.UI.Xaml.Controls;
using XamlToolkit.WinUI.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Controls;

[SampleBoolOption("Enabled", true, Title = nameof(RadialGauge.IsEnabled))]
[SampleNumericOption("Value", 120, 0, 240, 1, Title = nameof(RadialGauge.Value))]
[SampleTextOption("ValueStringFormat", "{}", Title = nameof(RadialGauge.ValueStringFormat))]
[SampleNumericOption("StepSize", 30, 5, 30, 1, Title = nameof(RadialGauge.StepSize))]
[SampleBoolOption("IsInteractive", true, Title = nameof(RadialGauge.IsInteractive))]
[SampleNumericOption("TickSpacing", 15, 10, 30, 1, Title = nameof(RadialGauge.TickSpacing))]
[SampleNumericOption("ScaleWidth", 12, 4, 50, 1, Title = nameof(RadialGauge.ScaleWidth))]
[SampleNumericOption("MinAngle", -150, -150, 360, 1, Title = nameof(RadialGauge.MinAngle))]
[SampleNumericOption("MaxAngle", 150, 0, 360, 1, Title = nameof(RadialGauge.MaxAngle))]
[SampleNumericOption("NeedleWidth", 4, 0, 10, 1, Title = nameof(RadialGauge.NeedleWidth))]
[SampleNumericOption("NeedleLength", 60, 0, 100, 1, Title = nameof(RadialGauge.NeedleLength))]
[SampleNumericOption("TickLength", 6, 0, 30, 1, Title = nameof(RadialGauge.TickLength))]
[SampleNumericOption("TickWidth", 2, 0, 30, 1, Title = nameof(RadialGauge.TickWidth))]
[SampleNumericOption("ScalePadding", 0, 0, 100, 1, Title = nameof(RadialGauge.ScalePadding))]
[SampleNumericOption("TickPadding", 24, 0, 100, 1, Title = nameof(RadialGauge.TickPadding))]
[SampleNumericOption("ScaleTickWidth", 0, 0, 20, 1, Title = nameof(RadialGauge.ScaleTickWidth))]
public sealed partial class RadialGaugeExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((RadialGaugeExample)s).Bindings.StopTracking();
    }
}
