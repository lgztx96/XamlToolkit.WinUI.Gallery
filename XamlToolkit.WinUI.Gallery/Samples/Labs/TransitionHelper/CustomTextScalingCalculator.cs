using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Numerics;
using XamlToolkit.Labs.WinUI;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

/// <summary>
/// Scales a <see cref="TextBlock"/> proportionally to the change in font size between source and target.
/// </summary>
public sealed partial class CustomTextScalingCalculator : IScalingCalculator
{
    /// <inheritdoc/>
    public Vector2 GetScaling(UIElement source, UIElement target)
    {
        var sourceText = FindDescendantOrSelf<TextBlock>(source);
        var targetText = FindDescendantOrSelf<TextBlock>(target);

        if (sourceText is not null && targetText is not null && sourceText.FontSize > 0)
        {
            var scale = targetText.FontSize / sourceText.FontSize;
            return new Vector2((float)scale);
        }

        return Vector2.One;
    }

    private static T? FindDescendantOrSelf<T>(DependencyObject? element)
        where T : DependencyObject
    {
        if (element is null)
        {
            return null;
        }

        if (element is T match)
        {
            return match;
        }

        int count = VisualTreeHelper.GetChildrenCount(element);
        for (int i = 0; i < count; i++)
        {
            if (FindDescendantOrSelf<T>(VisualTreeHelper.GetChild(element, i)) is T result)
            {
                return result;
            }
        }

        return null;
    }
}
