using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using XamlToolkit.WinUI.Markdown;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SampleBoolOption("IsTextSelectionEnabled", true, Title = nameof(MarkdownView.IsTextSelectionEnabled))]
[SampleBoolOption("AutoScrollToEnd", true, Title = nameof(MarkdownView.AutoScrollToEnd))]
[SampleTextOption("BaseUrl", "", Title = nameof(MarkdownView.BaseUrl))]
public sealed partial class MarkdownViewFullExample : UserControl
{
    private DispatcherQueueTimer? _streamTimer;
    private string _streamSource = "";
    private int _streamIndex;
    private readonly Random _streamRandom = new();

    public string MarkdownText { get; } = """
        # MarkdownView

        This is a **feature showcase** of the `MarkdownView` control. It renders through a
        Direct2D composition surface and uses DirectWrite for text layout, so it can display
        large documents and animated images without a XAML element per block.

        ## Streaming

        Press **Stream document** to replay this document through `Reset()` and `Append()`.
        The control completes unclosed emphasis, code spans and links before parsing each
        snapshot, while `AutoScrollToEnd` keeps the growing document in view.

        ## Animated images

        ![Animated spinner](https://media.giphy.com/media/3oEjI6SIIHBdRxXI40/giphy.gif)

        GIF, animated WebP and APNG all play in place and are redrawn through a dirty
        rectangle instead of a full surface repaint.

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

        ## Diagrams

        ```mermaid
        flowchart LR
            A[Markdown] --> B{Parse}
            B --> C[Blocks]
            C --> D[Direct2D]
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

        An inline link: [CommunityToolkit](https://github.com/CommunityToolkit). A bare URL
        becomes an autolink: https://learn.microsoft.com.

        ## Horizontal Rule

        ---
        """;

    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MarkdownViewFullExample)s).Bindings.StopTracking();

        _streamTimer = DispatcherQueue.CreateTimer();
        _streamTimer.Interval = TimeSpan.FromMilliseconds(16);
        _streamTimer.IsRepeating = true;

        Loaded += MarkdownViewSample_Loaded;
        Unloaded += MarkdownViewSample_Unloaded;
    }

    private void OnStreamClick(object sender, RoutedEventArgs e)
    {
        if (_streamTimer is null)
        {
            return;
        }

        _streamTimer.Stop();
        // Reset clears the document and starts a new implicit stream; the first Append
        // then seeds it from the (now empty) Text.
        MarkdownView.Reset();
        _streamSource = MarkdownText;
        _streamIndex = 0;
        StreamStatus.Text = "Streaming…";

        if (_streamSource.Length == 0)
        {
            StreamStatus.Text = "";
            return;
        }

        _streamTimer.Start();
    }

    private void OnResetClick(object sender, RoutedEventArgs e)
    {
        _streamTimer?.Stop();
        MarkdownView.Reset();
        _streamSource = "";
        _streamIndex = 0;
        StreamStatus.Text = "";
    }

    private void OnStreamTick(DispatcherQueueTimer sender, object args)
    {
        var remaining = _streamSource.Length - _streamIndex;
        if (remaining <= 0)
        {
            sender.Stop();
            StreamStatus.Text = "Stream complete";
            return;
        }

        // Keep the chunk boundary outside a UTF-16 surrogate pair. HSTRING conversion
        // replaces an unpaired surrogate with U+FFFD, so splitting one would corrupt it.
        var end = Math.Min(_streamIndex + _streamRandom.Next(4, 33), _streamSource.Length);
        if (end < _streamSource.Length
            && char.IsHighSurrogate(_streamSource[end - 1])
            && char.IsLowSurrogate(_streamSource[end]))
        {
            end--;
        }

        MarkdownView.Append(_streamSource[_streamIndex..end]);
        _streamIndex = end;
        StreamStatus.Text = $"Streaming {_streamIndex}/{_streamSource.Length}";

        if (_streamIndex >= _streamSource.Length)
        {
            sender.Stop();
            StreamStatus.Text = "Stream complete";
        }
    }

    private void MarkdownViewSample_Loaded(object sender, RoutedEventArgs e)
    {
        if (_streamTimer is not null)
        {
            _streamTimer.Tick -= OnStreamTick;
            _streamTimer.Tick += OnStreamTick;
        }

        MarkdownView.LinkClicked -= MarkdownView_LinkClicked;
        MarkdownView.LinkClicked += MarkdownView_LinkClicked;
    }

    private void MarkdownViewSample_Unloaded(object sender, RoutedEventArgs e)
    {
        _streamTimer?.Stop();
        if (_streamTimer is not null)
        {
            _streamTimer.Tick -= OnStreamTick;
        }

        MarkdownView.LinkClicked -= MarkdownView_LinkClicked;
    }

    private void MarkdownView_LinkClicked(object? sender, LinkClickedEventArgs e)
    {
        Debug.WriteLine($"Link Clicked: {e.Uri}");
    }
}
