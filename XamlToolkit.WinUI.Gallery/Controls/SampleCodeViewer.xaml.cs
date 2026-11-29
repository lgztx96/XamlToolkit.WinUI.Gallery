using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Windows.ApplicationModel.DataTransfer;
using Windows.UI;

namespace XamlToolkit.WinUI.Gallery.Controls;

public sealed partial class SampleCodeViewer : UserControl
{
    private static readonly (string Key, string Label, string Tag)[] Languages =
    [
        ("xaml", "XAML", "xaml"),
        ("csharp", "C#", "csharp"),
        ("cpp", "C++", "cpp"),
        ("idl", "IDL", "idl"),
    ];

    private readonly Dictionary<string, string> _code = [];

    private readonly Dictionary<string, Brush> _brushCache = [];

    private IList<Substitution> _substitutions = Array.Empty<Substitution>();

    private string _currentTag = string.Empty;
    private string _currentCode = string.Empty;

    public SampleCodeViewer()
    {
        InitializeComponent();
        ActualThemeChanged += OnActualThemeChanged;
    }

    public static readonly DependencyProperty SnippetSourceProperty = DependencyProperty.Register(
        nameof(SnippetSource), typeof(string), typeof(SampleCodeViewer), new PropertyMetadata(null, OnSnippetSourceChanged));

    public static readonly DependencyProperty SubstitutionsProperty = DependencyProperty.Register(
        nameof(Substitutions), typeof(IList<Substitution>), typeof(SampleCodeViewer), new PropertyMetadata(null, OnSubstitutionsChanged));

    public string SnippetSource
    {
        get => (string)GetValue(SnippetSourceProperty);
        set => SetValue(SnippetSourceProperty, value);
    }

    public IList<Substitution> Substitutions
    {
        get => (IList<Substitution>)GetValue(SubstitutionsProperty);
        set => SetValue(SubstitutionsProperty, value);
    }

    private static void OnSnippetSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleCodeViewer)d).Load((string)e.NewValue);

    private static void OnSubstitutionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleCodeViewer)d).SetSubstitutions((IList<Substitution>?)e.NewValue);

    private void Load(string? source)
    {
        if (string.IsNullOrEmpty(source))
        {
            return;
        }

        Populate(ParseSections(FileLoader.ReadText(source)));
    }

    public void SetCode(IReadOnlyDictionary<string, string> sections)
    {
        Populate(sections);
    }

    private void Populate(IReadOnlyDictionary<string, string> sections)
    {
        _code.Clear();
        LanguageBar.Items.Clear();

        foreach (var (key, label, tag) in Languages)
        {
            if (sections.TryGetValue(key, out string? code) && code is not null)
            {
                _code[tag] = code;
                LanguageBar.Items.Add(new SelectorBarItem { Text = label, Tag = tag });
            }
        }

        if (LanguageBar.Items.Count > 0)
        {
            LanguageBar.SelectedItem = LanguageBar.Items[0];
        }
    }

    private void SetSubstitutions(IList<Substitution>? substitutions)
    {
        foreach (var sub in _substitutions)
        {
            sub.ValueChanged -= OnSubstitutionChanged;
        }

        _substitutions = substitutions ?? Array.Empty<Substitution>();

        foreach (var sub in _substitutions)
        {
            sub.ValueChanged += OnSubstitutionChanged;
        }

        ReRenderCurrent();
    }

    private void OnSubstitutionChanged(object? sender, EventArgs e) => ReRenderCurrent();

    private void ReRenderCurrent()
    {
        if (_currentTag.Length > 0 && _code.TryGetValue(_currentTag, out string? code) && code is not null)
        {
            Render(code, _currentTag);
        }
    }

    private void LanguageBar_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
    {
        if (sender.SelectedItem is SelectorBarItem { Tag: string tag } && _code.TryGetValue(tag, out string? code) && code is not null)
        {
            Render(code, tag);
        }
    }

    private void Render(string code, string tag)
    {
        _currentTag = tag;
        _currentCode = ApplySubstitutions(code);

        bool isDark = ActualTheme == ElementTheme.Dark;
        //CodeScroll.Background = GetBrush(CodeHighlighter.GetBackground(isDark));
        CodeBlock.Foreground = GetBrush(CodeHighlighter.GetForeground(isDark));

        IReadOnlyList<CodeSpan> spans = CodeHighlighter.Highlight(_currentCode.TrimEnd('\r', '\n'), tag, isDark);

        RenderSpans(spans);
    }

    private void OnActualThemeChanged(FrameworkElement sender, object args) => ReRenderCurrent();

    private void RenderSpans(IReadOnlyList<CodeSpan> spans)
    {
        CodeBlock.Inlines.Clear();

        foreach (CodeSpan span in spans)
        {
            if (span.Text == "\n")
            {
                CodeBlock.Inlines.Add(new LineBreak());
                continue;
            }

            var run = new Run { Text = span.Text };
            if (span.Foreground is not null)
            {
                run.Foreground = GetBrush(span.Foreground);
            }
            if (span.Bold)
            {
                run.FontWeight = FontWeights.Bold;
            }
            if (span.Italic)
            {
                run.FontStyle = Windows.UI.Text.FontStyle.Italic;
            }

            CodeBlock.Inlines.Add(run);
        }
    }

    private Brush GetBrush(string hex)
    {
        if (!_brushCache.TryGetValue(hex, out Brush? brush))
        {
            brush = new SolidColorBrush(ParseColor(hex));
            _brushCache[hex] = brush;
        }

        return brush;
    }

    private static Color ParseColor(ReadOnlySpan<char> hex)
    {
        var h = hex.TrimStart('#');
        if (h.Length == 6)
        {
            return Color.FromArgb(
                0xFF,
                byte.Parse(h.Slice(0, 2), NumberStyles.HexNumber),
                byte.Parse(h.Slice(2, 2), NumberStyles.HexNumber),
                byte.Parse(h.Slice(4, 2), NumberStyles.HexNumber));
        }

        if (h.Length == 8)
        {
            return Color.FromArgb(
                byte.Parse(h.Slice(6, 2), NumberStyles.HexNumber),
                byte.Parse(h.Slice(0, 2), NumberStyles.HexNumber),
                byte.Parse(h.Slice(2, 2), NumberStyles.HexNumber),
                byte.Parse(h.Slice(4, 2), NumberStyles.HexNumber));
        }

        return Color.FromArgb(0, 0, 0, 0);
    }

    private string ApplySubstitutions(string code)
    {
        if (_substitutions.Count == 0)
        {
            return code;
        }

        string result = code;
        foreach (var sub in _substitutions)
        {
            result = result.Replace("$(" + sub.Key + ")", sub.ValueAsString());
        }

        return result;
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentCode.Length == 0)
        {
            return;
        }

        var package = new DataPackage();
        package.SetText(_currentCode);
        Clipboard.SetContent(package);
    }

    private static Dictionary<string, string> ParseSections(string text)
    {
        var sections = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string? current = null;
        var buffer = new StringBuilder();

        foreach (string rawLine in text.Split('\n'))
        {
            string line = rawLine.TrimEnd('\r');

            if (line.StartsWith("--- ", StringComparison.Ordinal))
            {
                if (current is not null)
                {
                    sections[current] = buffer.ToString();
                }

                current = line[4..].Trim();
                buffer.Clear();
            }
            else if (current is not null)
            {
                buffer.AppendLine(line);
            }
        }

        if (current is not null)
        {
            sections[current] = buffer.ToString();
        }

        return sections;
    }
}
