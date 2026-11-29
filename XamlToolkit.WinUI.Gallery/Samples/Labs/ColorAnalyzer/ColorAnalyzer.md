The `ColorAnalyzer` component groups two helpers: `ContrastHelper`, which adjusts a foreground
color to keep it readable against a background, and `ColorPaletteSampler`, which generates a
color palette from an image or any other `UIElement`.

## ContrastHelper

The contrast helper can be applied to a `TextBlock` or `Control` to apply updates on its
`Foreground` property.

When checking the original contrast ratio, `ContrastHelper` will attempt to grab the
`Foreground` as a `SolidColorBrush`. If the original `Foreground` is not a `SolidColorBrush` it
will default to `Colors.Transparent` and always apply a raised contrast color.

If you are not using a `TextBlock` or `Control`, you can directly apply `ContrastHelper` to a
`SolidColorBrush`. For example, you can adjust the stroke of a `Shape` by applying the helper on
the `SolidColorBrush` inside the `Shape.Stroke` property.

## ColorPaletteSampler

`ColorPaletteSampler` is a resource that generates a color palette from any `UIElement`, but most
notably from an `Image`. After the palette is generated, you can use a `PaletteSelector` or a
collection of `PaletteSelector` items to select colors from the palette to bind to in the UI.

### AccentColorPaletteSelector

The `AccentColorPaletteSelector` can be used to extract accent colors from an image. An accent
color is a color that stands out, which we detect by looking for colors following a "colorness"
formula.

### BaseColorPaletteSelector

The `BaseColorPaletteSelector` can be used to extract basic colors from an image. Basic colors
are colors that stand out less, which we detect by using the same "colorness" formula as accent
colors, but inverting the results.

### ColorWeightPaletteSelector

The `ColorWeightPaletteSelector` can be used to determine which colors cover the most area in an
image.

### Using multiple `PaletteSelector` items

Finally, multiple `PaletteSelector` items can be used together in a single `ColorPaletteSampler`
to extract any combination of color data from an image.
