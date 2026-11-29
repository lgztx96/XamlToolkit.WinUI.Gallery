The `ScrollViewerExtensions` type provides extension methods to improve your [`ScrollViewer`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.scrollviewer) implementation.

> **Platform APIs:** `ScrollViewerExtensions`

## ScrollBarMargin

The `ScrollBarMargin` property provides a way to assign a [`Thickness`](https://learn.microsoft.com/dotnet/api/system.windows.thickness) to the vertical/horizontal [`ScrollBar`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.primitives.scrollbar) of your container.

Here is how this property can be used in XAML:

```xaml
<Page xmlns:ui="using:XamlToolkit.WinUI">
    <ListView ui:ScrollViewerExtensions.HorizontalScrollBarMargin="2, 2, 2, 2">
        <!-- ListView Item -->
    </ListView>

    <ListView ui:ScrollViewerExtensions.VerticalScrollBarMargin="2, 2, 2, 2">
        <!-- ListView Item -->
    </ListView>
</Page>
```

And here it is in action in a more complex example, where the margin is also bound:

```xaml
<ListView
    Name="listView"
    xmlns:ui="using:XamlToolkit.WinUI"
    ui:ScrollViewerExtensions.VerticalScrollBarMargin="{Binding MinHeight, ElementName=MyHeaderGrid, Converter={StaticResource DoubleTopThicknessConverter}}">
    <ListView.Header>
        <controls:ScrollHeader Mode="Sticky">
            <Grid
                x:Name="MyHeaderGrid"
                MinHeight="100"
                Background="{ThemeResource SystemControlAccentAcrylicElementAccentMediumHighBrush}">
                <StackPanel HorizontalAlignment="Center" VerticalAlignment="Center">
                    <TextBlock
                        Margin="12"
                        FontSize="48"
                        FontWeight="Bold"
                        Foreground="{StaticResource Brush-White}"
                        Text="Scroll Header"
                        TextAlignment="Center"
                        TextWrapping="WrapWholeWords" />
                </StackPanel>
            </Grid>
        </controls:ScrollHeader>
    </ListView.Header>
</ListView>
```

This converter is used to just bind to top margin, moving only the `ScrollBar`'s top end.

```csharp
public class DoubleTopThicknessConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return new Thickness(0, (double)value, 0, 0);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        return ((Thickness)value).Top;
    }
}
```

> [!NOTE]
> It would also be possible to use `{x:Bind}` and replace the converter with a static function, which would also result in the code being checked at build-time and also running faster and more efficiently.

## Examples

You can find more examples in the [unit tests](https://github.com/windows-toolkit/WindowsCommunityToolkit/tree/rel/7.1.0/UnitTests).
