MarkdownView is the Direct2D renderer in the same Markdown package as `MarkdownTextBlock`. It paints the whole document into a composition drawing surface with DirectWrite text layout instead of building a XAML element tree, while keeping text selection, copy, scrolling and streaming support.

## Usage

Install the package:

```powershell
dotnet add package XamlToolkit.WinUI.Markdown
```

Then use the control from XAML or code:

```xml
<Page xmlns:md="using:XamlToolkit.WinUI.Markdown">
    <md:MarkdownView
        x:Name="Markdown"
        IsTextSelectionEnabled="True" />
</Page>
```

```csharp
Markdown.Text = "# Hello\n\nThis is **Markdown**.";
Markdown.LinkClicked += (sender, e) =>
{
    // Use e.Uri to open the link yourself.
    e.Handled = true;
};
```

Set `BaseUrl` to resolve relative links and images. `MarkdownView` inherits the control's `Foreground`, `FontFamily` and `FontSize`, but deliberately does not expose per-element style properties; use `MarkdownTextBlock` when you need to theme headings, code blocks, quotes or tables individually. `MarkdownView` has its own `ScrollViewer`, so it can be placed directly in a layout.

When the control is hosted inside another scrolling container, give it a bounded height (for example `Height="520"`); otherwise it is measured with infinite height and grows with the document instead of scrolling internally.

## Streaming

Use `Reset` once, then append each chunk as it arrives:

```csharp
MarkdownView.Reset();

await foreach (var chunk in response)
{
    MarkdownView.Append(chunk);
}
```

`Append` starts an implicit stream on its first call and keeps the current `Text` as its prefix. The control completes unclosed emphasis, code spans and links before parsing each snapshot. Call `Append` on the UI thread; updates are coalesced there. `Text` is updated to the raw accumulated stream once per rendered frame, so reading it during or after a stream returns the complete Markdown received so far. Setting `Text` replaces the document and cancels the active stream. `AutoScrollToEnd` follows the growing document.

## Selection and copying

`IsTextSelectionEnabled` enables mouse/touch selection. The view also implements `CanCopy`, `SelectAll`, `ClearSelection`, `Copy` and `ScrollToEnd` for keyboard shortcuts and app commands. Selection uses the same text as the rendered document; code blocks copy back to their source.

## Animated images

`MarkdownView` decodes images with Rust libraries rather than WIC. PNG, JPEG, GIF, WebP, BMP and ICO are supported; animated GIF, animated WebP and APNG play in place. Animation frames are updated through a dirty rectangle on the composition surface, so the rest of the document is not repainted for every frame.

Set `ImageProvider` to load images yourself. The provider returns a readable stream and the control decodes it with the same Rust pipeline.

## Mermaid diagrams

The package contains two native variants: `Slim` (default) and `Full`. Mermaid fences render as code blocks in the slim build; select the full build to render the diagrams:

```xml
<PropertyGroup>
    <XamlToolkitMarkdownVariant>Full</XamlToolkitMarkdownVariant>
</PropertyGroup>
```

This sample selects `Full`.

## Feature Showcase

See all the Markdown features supported by the Direct2D renderer, including LaTeX math, Mermaid diagrams and animated images. Press **Stream document** to replay the showcase through `Reset()` and `Append()`.

## Interactive Live Editor

Type Markdown and see `MarkdownView` re-render in real-time. The editor binds `TextBox.Text` to the view's `Text` property.
