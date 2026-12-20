namespace XamlToolkit.WinUI.Gallery.Samples.Converters;

[SamplePage("Converters", "Converters", "Commonly used converters that modify data as it passes through the binding engine.", "XamlToolkit.WinUI.Converters", Order = 1, Icon = "ms-appx:///Assets/Icons/Converters.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.WinUI.Converters")]
[SamplePackage("XamlToolkit.WinUI.Converters", "XamlToolkit.WinUI.Converters.Native", "0.10.0-alpha")]
[SampleExample("Samples/Converters/Converters.BoolNegationConverter.toml", typeof(BoolNegationConverterExample))]
[SampleExample("Samples/Converters/Converters.BoolToObjectConverter.toml", typeof(BoolToObjectConverterExample))]
[SampleExample("Samples/Converters/Converters.BoolToVisibilityConverter.toml", typeof(BoolToVisibilityConverterExample))]
[SampleExample("Samples/Converters/Converters.CollectionVisibilityConverter.toml", typeof(CollectionVisibilityConverterExample))]
[SampleExample("Samples/Converters/Converters.ColorToDisplayNameConverter.toml", typeof(ColorToDisplayNameConverterExample))]
[SampleExample("Samples/Converters/Converters.DoubleToObjectConverter.toml", typeof(DoubleToObjectConverterExample))]
[SampleExample("Samples/Converters/Converters.DoubleToVisibilityConverter.toml", typeof(DoubleToVisibilityConverterExample))]
[SampleExample("Samples/Converters/Converters.EmptyStringToObjectConverter.toml", typeof(EmptyStringToObjectConverterExample))]
[SampleExample("Samples/Converters/Converters.FileSizeToFriendlyStringConverter.toml", typeof(FileSizeToFriendlyStringConverterExample))]
[SampleExample("Samples/Converters/Converters.StringFormatConverter.toml", typeof(StringFormatConverterExample))]
[SampleExample("Samples/Converters/Converters.StringVisibilityConverter.toml", typeof(StringVisibilityConverterExample))]
[SampleExample("Samples/Converters/Converters.TypeToObjectConverter.toml", typeof(TypeToObjectConverterExample))]
[SampleExample("Samples/Converters/Converters.VisibilityToBoolConverter.toml", typeof(VisibilityToBoolConverterExample))]
public sealed partial class ConvertersSample : SampleSectionPage
{
}
