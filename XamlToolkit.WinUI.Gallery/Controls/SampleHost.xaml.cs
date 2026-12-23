using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using System.Collections.Generic;
using XamlToolkit.WinUI.Gallery.Options;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// Hosts a single gallery sample: the live example, its optional options pane, and a collapsible
/// source-code viewer showing the XAML / C# / C++ / IDL snippets.
/// </summary>
/// <remarks>
/// Mirrors <c>ToolkitSampleRenderer</c> from the original app, which renders only the sample card.
/// The page title, description, "Source code" URL and NuGet package list belong to the page-level
/// header (<see cref="SampleHeader"/>, via <see cref="SectionList"/>) — not to this control.
/// </remarks>
[ContentProperty(Name = nameof(Example))]
public sealed partial class SampleHost : UserControl
{
    public SampleHost()
    {
        InitializeComponent();
    }

    public static readonly DependencyProperty SnippetSourceProperty = DependencyProperty.Register(
        nameof(SnippetSource), typeof(string), typeof(SampleHost), new PropertyMetadata(null, OnSnippetSourceChanged));

    public static readonly DependencyProperty ExampleProperty = DependencyProperty.Register(
        nameof(Example), typeof(object), typeof(SampleHost), new PropertyMetadata(null, OnExampleChanged));

    public static readonly DependencyProperty SubstitutionsProperty = DependencyProperty.Register(
        nameof(Substitutions), typeof(IList<Substitution>), typeof(SampleHost), new PropertyMetadata(null, OnSubstitutionsChanged));

    public static readonly DependencyProperty OptionsProperty = DependencyProperty.Register(
        nameof(Options), typeof(IReadOnlyList<ISampleOption>), typeof(SampleHost), new PropertyMetadata(null, OnOptionsChanged));

    public static readonly DependencyProperty MetadataSourceProperty = DependencyProperty.Register(
        nameof(MetadataSource), typeof(string), typeof(SampleHost), new PropertyMetadata(null, OnMetadataSourceChanged));

    /// <summary>Path to a <c>--- xaml</c> / <c>--- csharp</c> snippet file, as an alternative to TOML.</summary>
    public string SnippetSource
    {
        get => (string)GetValue(SnippetSourceProperty);
        set => SetValue(SnippetSourceProperty, value);
    }

    public object Example
    {
        get => GetValue(ExampleProperty);
        set => SetValue(ExampleProperty, value);
    }

    public IList<Substitution> Substitutions
    {
        get => (IList<Substitution>)GetValue(SubstitutionsProperty);
        set => SetValue(SubstitutionsProperty, value);
    }

    public IReadOnlyList<ISampleOption> Options
    {
        get => (IReadOnlyList<ISampleOption>)GetValue(OptionsProperty);
        set => SetValue(OptionsProperty, value);
    }

    /// <summary>Relative path to the sample's <c>.toml</c> metadata; supplies the code snippets.</summary>
    public string MetadataSource
    {
        get => (string)GetValue(MetadataSourceProperty);
        set => SetValue(MetadataSourceProperty, value);
    }

    private static void OnSnippetSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleHost)d).CodeViewer.SnippetSource = (string)e.NewValue;

    private static void OnExampleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleHost)d).ExamplePresenter.Content = e.NewValue;

    private static void OnSubstitutionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleHost)d).CodeViewer.Substitutions = (IList<Substitution>)e.NewValue;

    private static void OnOptionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var host = (SampleHost)d;
        var options = (IReadOnlyList<ISampleOption>)e.NewValue;
        host.OptionsRenderer.Options = options;
        host.OptionsScrollViewer.Visibility = options is { Count: > 0 } ? Visibility.Visible : Visibility.Collapsed;
    }

    private static void OnMetadataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleHost)d).LoadMetadata((string)e.NewValue);

    private IReadOnlyDictionary<string, string>? _pendingCode;

    private void LoadMetadata(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        var metadata = SampleMetadataLoader.Load(path);
        var sections = metadata.Code?.ToSections() ?? new Dictionary<string, string>();

        // The code viewer stays empty until it is expanded so that pages with many examples
        // don't allocate the highlighted text runs for code that is never shown.
        if (SourcecodeExpander.IsExpanded)
        {
            CodeViewer.SetCode(sections);
        }
        else
        {
            _pendingCode = sections;
        }
    }

    private void SourcecodeExpander_Expanding(Expander sender, ExpanderExpandingEventArgs args)
    {
        if (_pendingCode is not null)
        {
            CodeViewer.SetCode(_pendingCode);
            _pendingCode = null;
        }
    }

    private void ThemeBtn_OnClick(object sender, RoutedEventArgs e)
    {
        // Flip just this sample's content to the opposite theme, independent of the app theme.
        ContentPageHolder.RequestedTheme = ContentPageHolder.ActualTheme == ElementTheme.Dark
            ? ElementTheme.Light
            : ElementTheme.Dark;

        // Show a solid backdrop when the sample's theme no longer matches the app theme, since
        // WinUI's translucent brushes look wrong over a mismatched background.
        ThemeBG.Visibility = ActualTheme != ContentPageHolder.RequestedTheme
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void FlowDirectionBtn_OnClick(object sender, RoutedEventArgs e)
    {
        ExamplePresenter.FlowDirection = ExamplePresenter.FlowDirection == FlowDirection.LeftToRight
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;
    }

    private void CodeBtn_OnClick(object sender, RoutedEventArgs e)
    {
        SourcecodeExpander.IsExpanded = !SourcecodeExpander.IsExpanded;
    }
}
