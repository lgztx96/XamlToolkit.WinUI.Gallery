using Microsoft.UI.Xaml.Controls;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class MarkdownTextBlockLiveEditorExample : UserControl
{
    public MarkdownTextBlockLiveEditorExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((MarkdownTextBlockLiveEditorExample)s).Bindings.StopTracking();
        MarkdownTextBox.Text = """
            # Hello World

            Try typing some **markdown** here!

            - Item 1
            - Item 2
            - [ ] Task item

            > This is a blockquote

            Inline math $E = mc^2$ and a diagram:

            ```mermaid
            flowchart LR
                A[Write] --> B[Render]
            ```

            ```csharp
            Console.WriteLine("Hello, World!");
            ```
            """;
    }
}
