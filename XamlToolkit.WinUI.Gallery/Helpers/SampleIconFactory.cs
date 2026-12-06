using Microsoft.UI.Xaml.Controls;
using System;
using System.Globalization;

namespace XamlToolkit.WinUI.Gallery.Helpers;

/// <summary>
/// Creates sample icons using the same strategy as the WinUI Gallery: glyph strings
/// become <see cref="FontIcon"/>s and raster images become <see cref="BitmapIcon"/>s.
/// </summary>
internal static class SampleIconFactory
{
    // Segoe Fluent Icons "Page" glyph, used when a sample doesn't specify an icon.
    private const string DefaultGlyph = "\uE8B7";

    private const double IconSize = 40;
    private const double GlyphFontSize = 32;

    /// <summary>
    /// Creates a fresh icon element. Callers own the element, so each card and
    /// navigation item gets its own instance.
    /// </summary>
    public static IconElement CreateIconElement(string? icon)
    {
        if (TryGetGlyph(icon, out string glyph))
        {
            return new FontIcon
            {
                Glyph = glyph,
                FontSize = GlyphFontSize,
                Width = IconSize,
                Height = IconSize,
            };
        }

        if (TryGetImageUri(icon, out Uri? imageUri))
        {
            return new BitmapIcon
            {
                UriSource = imageUri,
                ShowAsMonochrome = false,
                Width = IconSize,
                Height = IconSize,
            };
        }

        return new FontIcon
        {
            Glyph = DefaultGlyph,
            FontSize = GlyphFontSize,
            Width = IconSize,
            Height = IconSize,
        };
    }

    private static bool TryGetImageUri(string? icon, out Uri? uri)
    {
        uri = null;
        if (string.IsNullOrWhiteSpace(icon))
        {
            return false;
        }

        if (!icon.EndsWith(".png", StringComparison.OrdinalIgnoreCase) &&
            !icon.EndsWith(".ico", StringComparison.OrdinalIgnoreCase) &&
            !icon.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
            !icon.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        uri = new Uri(icon, UriKind.RelativeOrAbsolute);
        return true;
    }

    // Accepts "\uE8F1", "\U0001F600", "&#xE8F1;", "U+E8F1" or a raw single glyph.
    private static bool TryGetGlyph(string? icon, out string glyph)
    {
        glyph = string.Empty;
        if (string.IsNullOrWhiteSpace(icon))
        {
            return false;
        }

        if (icon.Length == 1)
        {
            glyph = icon;
            return true;
        }

        string? code = null;
        if (icon.StartsWith("\\u", StringComparison.Ordinal))
        {
            code = icon[2..];
        }
        else if (icon.StartsWith("\\U", StringComparison.Ordinal))
        {
            code = icon[2..];
        }
        else if (icon.StartsWith("&#x", StringComparison.Ordinal) &&
                 icon.EndsWith(';'))
        {
            code = icon[3..^1];
        }
        else if (icon.StartsWith("U+", StringComparison.OrdinalIgnoreCase))
        {
            code = icon[2..];
        }

        if (code is not null &&
            int.TryParse(code, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int value) &&
            value is > 0 and <= 0x10FFFF)
        {
            glyph = char.ConvertFromUtf32(value);
            return true;
        }

        return false;
    }
}