using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;
using XamlToolkit.WinUI.Markdown;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsTextSelectionEnabled", true, Title = nameof(MarkdownTextBlock.IsTextSelectionEnabled))]
public sealed partial class MarkdownTextBlockFullExample : UserControl
{
    public string MarkdownText { get; } = """
        # MarkdownTextBlock

        This is a **feature showcase** of the `MarkdownTextBlock` control, powered by the *md4c* parser.
        On top of CommonMark it renders tables, task lists, ~~strikethrough~~, ^superscript^, ~subscript~, wiki links,
        LaTeX math and Mermaid diagrams.

        ## Headings

        ### Heading 3

        #### Heading 4

        ##### Heading 5

        ###### Heading 6

        ## Emphasis

        Text can be *italic*, **bold**, ***bold and italic***, ~~strikethrough~~, ^superscript^, or ~subscript~.

        ## Lists

        - Unordered item 1
        - Unordered item 2
          - Nested item
            - Deeply nested item

        1. Ordered item 1
        2. Ordered item 2
           1. Nested ordered item

        ## Task Lists

        - [ ] Not started
        - [x] Completed

        ## Code

        Inline code: `Console.WriteLine("Hello")`.

        ```csharp
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, world!");
        }
        ```

        ## Math

        Inline math: $E = mc^2$ and the fraction $\frac{a}{b}$.

        $$
        \int_0^\infty e^{-x}\,dx = 1
        $$

        $$
        \begin{pmatrix} a & b \\ c & d \end{pmatrix}
        \begin{pmatrix} x \\ y \end{pmatrix} =
        \begin{pmatrix} ax + by \\ cx + dy \end{pmatrix}
        $$

        ## Diagrams

        A Mermaid flowchart is rasterized to an image:

        ```mermaid
        flowchart LR
            A[Markdown] --> B{Parse}
            B --> C[Blocks]
            C --> D[WinUI]
        ```

        ## Block Quotes

        > This is a block quote.
        >
        > > A nested quote.

        ## Tables

        | Left     | Center | Right |
        |:---------|:------:|------:|
        | a        | b      | c     |
        | 1        | 2      | 3     |

        ## Links

        An inline link: [CommunityToolkit](https://github.com/CommunityToolkit). A bare URL becomes an autolink: https://learn.microsoft.com.

        A wiki link shows its label and navigates to its target: [[https://github.com/lgztx96/CommunityToolkit.WinUI|MarkdownTextBlock source]].

        ## Horizontal Rule

        ---
        """;

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MarkdownTextBlockFullExample)s).Bindings.StopTracking();

        Loaded += MarkdownTextBlockSample_Loaded;
        Unloaded += MarkdownTextBlockSample_Unloaded;
    }

    // Subscribed on load and removed on unload on purpose: a control event holds its handler
    // strongly, so a handler that is never removed keeps this sample alive — and with it the
    // control's own reference count, which then never reaches zero.
    private void MarkdownTextBlockSample_Loaded(object sender, RoutedEventArgs e)
    {
        MarkdownTextBlock.LinkClicked -= MarkdownTextBlock_LinkClicked;
        MarkdownTextBlock.LinkClicked += MarkdownTextBlock_LinkClicked;
    }

    private void MarkdownTextBlockSample_Unloaded(object sender, RoutedEventArgs e)
    {
        MarkdownTextBlock.LinkClicked -= MarkdownTextBlock_LinkClicked;
    }

    private void MarkdownTextBlock_LinkClicked(object? sender, LinkClickedEventArgs e)
    {
        Debug.WriteLine($"Link Clicked: {e.Uri}");
    }
}
