`UIElementExtensions` provides a simple way to extend the [`UIElement`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.uielement) class with attached properties.

## ClipToBounds

The `ClipToBounds` property allows you to indicate whether to clip the content of this element (or content coming from the child elements of this element) to fit into the size of the containing element. Toggle the "Clip to bounds" option to see the overflowing rectangles get clipped to the container:

```xaml
<Grid ui:UIElementExtensions.ClipToBounds="True" Width="148" Height="148">
    <Rectangle Width="100" Height="100" Fill="Red">
        <Rectangle.RenderTransform>
            <TranslateTransform X="-50" Y="-50" />
        </Rectangle.RenderTransform>
    </Rectangle>
</Grid>
```

## Cursor

The `Cursor` attached property enables you to easily change the mouse cursor over specific `FrameworkElement` instances. Values of this property are values from the [`InputSystemCursorShape`](https://learn.microsoft.com/uwp/api/microsoft.ui.input.inputsystemcursorshape) type:

```xaml
<Border
    ui:UIElementExtensions.Cursor="Hand"
    Width="220" Height="120" Background="DeepSkyBlue"
    HorizontalAlignment="Left" VerticalAlignment="Center" />
```

> [!NOTE]
> Even though Microsoft recommends hover effects instead of custom cursors over interactive elements, custom cursors can be useful in some specific scenarios.
