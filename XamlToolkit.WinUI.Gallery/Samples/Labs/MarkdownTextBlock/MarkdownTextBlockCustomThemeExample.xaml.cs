using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.ComponentModel;
using Windows.UI;
using XamlToolkit.WinUI.Markdown;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleNumericOption("H1FontSize", 30, 20, 44, 1, Title = nameof(MarkdownTextBlock.H1FontSize))]
[SampleChoiceOption("HeadingColor", "DodgerBlue", "Coral", "MediumSeaGreen", "Gold", Title = nameof(MarkdownTextBlock.H1Foreground))]
[SampleChoiceOption("LinkColor", "DeepSkyBlue", "Coral", "MediumSeaGreen", Title = nameof(MarkdownTextBlock.LinkForeground))]
[SampleChoiceOption("QuoteColor", "DodgerBlue", "Coral", "MediumSeaGreen", "Gray", Title = nameof(MarkdownTextBlock.QuoteBorderBrush))]
public sealed partial class MarkdownTextBlockCustomThemeExample : UserControl
{
    public string MarkdownText { get; } = """
        # Custom Theme Demo

        This sample demonstrates the **custom theming** capabilities of the `MarkdownTextBlock` control. Use the options to restyle the headings, links and block quotes.

        ## Heading Styles

        Each heading level has a customizable foreground color and font size.

        ### Heading 3

        #### Heading 4

        ## Inline Code

        Here is some `inline code` with custom styling.

        ## Code Blocks

        ```csharp
        public class CustomTheme
        {
            public string Name { get; set; }
        }
        ```

        ## Block Quotes

        > This is a styled block quote with custom border and background color.

        ## Links

        Check out [this link](https://github.com/CommunityToolkit) - links have custom foreground colors.

        ## Tables

        | Feature | Status |
        |---------|--------|
        | Headings | Yes |
        | Quotes | Yes |

        ---

        ## Lists

        - Top level item
          - Nested item
        - Another item
        """;

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MarkdownTextBlockCustomThemeExample)s).Bindings.StopTracking();
        ApplyTheme();
        PropertyChanged += OnOptionChanged;
    }

    private void OnOptionChanged(object? sender, PropertyChangedEventArgs e) => ApplyTheme();

    // Every option goes straight onto a dependency property of the control. Writing the properties
    // re-renders the control on its own, so there is no theme object to rebuild and no need to force
    // a repaint by clearing and restoring Text.
    private void ApplyTheme()
    {
        Markdown.H1FontSize = H1FontSize;
        Markdown.H2FontSize = H1FontSize - 4;
        Markdown.H3FontSize = H1FontSize - 8;
        Markdown.H1Foreground = MakeBrush(HeadingColor);
        Markdown.H2Foreground = MakeBrush(HeadingColor);
        Markdown.H3Foreground = MakeBrush(HeadingColor);
        Markdown.LinkForeground = MakeBrush(LinkColor);
        Markdown.QuoteBorderBrush = MakeBrush(QuoteColor);
        Markdown.QuoteBackground = MakeBrush(QuoteColor, 20);
        Markdown.InlineCodeForeground = MakeBrush(LinkColor);
        Markdown.InlineCodeBackground = MakeBrush(LinkColor, 20);
    }

    private static SolidColorBrush MakeBrush(string color, byte alpha = 255) => color switch
    {
        "DodgerBlue" => new SolidColorBrush(Color.FromArgb(alpha, 0x1E, 0x90, 0xFF)),
        "DeepSkyBlue" => new SolidColorBrush(Color.FromArgb(alpha, 0x00, 0xBF, 0xFF)),
        "Coral" => new SolidColorBrush(Color.FromArgb(alpha, 0xFF, 0x7F, 0x50)),
        "MediumSeaGreen" => new SolidColorBrush(Color.FromArgb(alpha, 0x3C, 0xB3, 0x71)),
        "Gold" => new SolidColorBrush(Color.FromArgb(alpha, 0xFF, 0xD7, 0x00)),
        "Gray" => new SolidColorBrush(Color.FromArgb(alpha, 0x80, 0x80, 0x80)),
        _ => new SolidColorBrush(Colors.DodgerBlue),
    };
}
