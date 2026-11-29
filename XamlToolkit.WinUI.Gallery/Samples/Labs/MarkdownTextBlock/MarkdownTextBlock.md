MarkdownTextBlock is an evolution of the existing MarkdownTextBlock in the community toolkit. This new implementation uses the [md4c](https://github.com/mity/md4c) parser (UTF-8 C sources, vendored and compiled with the component) for parsing. This solves some long standing bugs and feature gaps in our existing implementation.

## Usage

Install the package:

```powershell
dotnet add package XamlToolkit.WinUI.Markdown
```

Then use the control from XAML or code:

```xml
<Page xmlns:md="using:XamlToolkit.WinUI.Markdown">
    <md:MarkdownTextBlock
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

Set `BaseUrl` to resolve relative links, and use the per-element properties (headings, code blocks, quotes, tables, links, images) or a custom theme dictionary to style the output. The control ships native code, so the project needs a concrete platform (`x64`, `x86` or `arm64`), not `AnyCPU`.

### Mermaid diagrams

The package contains two native variants: `Slim` (default) and `Full`. Mermaid fences render as code blocks in the slim build; select the full build to render the diagrams:

```xml
<PropertyGroup>
    <XamlToolkitMarkdownVariant>Full</XamlToolkitMarkdownVariant>
</PropertyGroup>
```

The value is case-insensitive. This sample selects `Full` so the diagrams below render.

## Feature Showcase

See all the markdown features and syntax supported by the control, including LaTeX math and Mermaid diagrams.

## Interactive Live Editor

Try typing markdown and see it rendered in real-time.

## Custom theme sample

Try different styling options for all markdown elements with a custom theme.
