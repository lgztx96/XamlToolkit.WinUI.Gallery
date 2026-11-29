using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using TextMateSharp.Grammars;
using TextMateSharp.Internal.Themes.Reader;
using TextMateSharp.Registry;
using TextMateSharp.Themes;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>A single colored span of source code produced by <see cref="CodeHighlighter"/>.</summary>
/// <param name="Text">The literal text of the span (never contains a newline).</param>
/// <param name="Foreground">Hex color (e.g. <c>#569CD6</c>), or <see langword="null"/> to inherit the control's foreground.</param>
/// <param name="Bold">Whether the span should be rendered bold.</param>
/// <param name="Italic">Whether the span should be rendered italic.</param>
public readonly record struct CodeSpan(string Text, string? Foreground, bool Bold, bool Italic);

/// <summary>
/// Tokenizes and colorizes source code with TextMateSharp. Built-in grammars (C#, C++, XML)
/// come from the <c>TextMateSharp.Grammars</c> package; the IDL grammar ships with the app and
/// is loaded from <c>Assets/Grammars/midl3.tmGrammar.json</c>.
/// </summary>
public static class CodeHighlighter
{
    // Language tag (used by the source viewer) -> TextMate scope name.
    private static readonly Dictionary<string, string> ScopeByTag = new(StringComparer.OrdinalIgnoreCase)
    {
        // XAML goes through the XML grammar, so element names are plain entity.name.tag — the
        // theme's own tag colour — instead of the invalid.* an HTML parse would produce.
        ["xaml"] = "text.xml",
        ["csharp"] = "source.cs",
        ["cpp"] = "source.cpp",
        ["idl"] = "source.midl3",
    };

    private const string MidlScope = "source.midl3";
    private const string MidlGrammarPath = "Assets/Grammars/midl3.tmGrammar.json";
    private const string LightThemePath = "Assets/Themes/github-light.json";

    private static readonly Lock Gate = new();

    private static RegistryOptions? _options;
    private static Registry? _registry;
    private static Theme? _darkTheme;
    private static Theme? _lightTheme;
    private static readonly Dictionary<string, IGrammar?> GrammarCache = new(StringComparer.Ordinal);

    /// <summary>
    /// Tokenizes <paramref name="code"/> and returns one span per token. A span whose
    /// <see cref="CodeSpan.Text"/> is <c>"\n"</c> marks a line break between source lines.
    /// </summary>
    public static List<CodeSpan> Highlight(string code, string tag, bool isDark)
    {
        if (!ScopeByTag.TryGetValue(tag, out string? scope))
        {
            return [new CodeSpan(code, null, false, false)];
        }

        IGrammar? grammar = GetGrammar(scope);
        if (grammar is null)
        {
            return [new CodeSpan(code, null, false, false)];
        }

        Theme theme = GetTheme(isDark);

        var spans = new List<CodeSpan>();
        IStateStack? stack = null;

        foreach (string line in SplitLines(code))
        {
            ITokenizeLineResult result = grammar.TokenizeLine(line, stack, TimeSpan.MaxValue);
            stack = result.RuleStack;

            foreach (IToken token in result.Tokens)
            {
                int start = Math.Min(token.StartIndex, line.Length);
                int end = Math.Min(token.EndIndex, line.Length);
                if (end <= start)
                {
                    continue;
                }

                spans.Add(BuildSpan(line.Substring(start, end - start), token.Scopes, theme));
            }

            spans.Add(new CodeSpan("\n", null, false, false));
        }

        // Drop the trailing line-break marker added after the final line.
        if (spans.Count > 0 && spans[^1].Text == "\n")
        {
            spans.RemoveAt(spans.Count - 1);
        }

        return spans;
    }

    private static CodeSpan BuildSpan(string text, IList<string> scopes, Theme theme)
    {
        string? foreground = null;
        FontStyle fontStyle = FontStyle.NotSet;

        foreach (ThemeTrieElementRule rule in theme.Match(scopes))
        {
            if (foreground is null && rule.foreground > 0)
            {
                foreground = theme.GetColor(rule.foreground);
            }

            if (fontStyle == FontStyle.NotSet && rule.fontStyle > 0)
            {
                fontStyle = rule.fontStyle;
            }
        }

        bool bold = (fontStyle & FontStyle.Bold) != 0;
        bool italic = (fontStyle & FontStyle.Italic) != 0;

        return new CodeSpan(text, foreground, bold, italic);
    }

    private static Registry Registry
    {
        get
        {
            if (_registry is null)
            {
                lock (Gate)
                {
                    _registry ??= new Registry(Options);
                }
            }

            return _registry;
        }
    }

    private static RegistryOptions Options
    {
        get
        {
            if (_options is null)
            {
                lock (Gate)
                {
                    _options ??= new RegistryOptions(ThemeName.VisualStudioDark);
                }
            }

            return _options;
        }
    }

    private static Theme GetTheme(bool isDark)
    {
        if (isDark)
        {
            if (_darkTheme is null)
            {
                lock (Gate)
                {
                    _darkTheme ??= Theme.CreateFromRawTheme(Options.LoadTheme(ThemeName.VisualStudioDark), Options);
                }
            }

            return _darkTheme;
        }

        if (_lightTheme is null)
        {
            lock (Gate)
            {
                _lightTheme ??= LoadLightTheme();
            }
        }

        return _lightTheme;
    }

    /// <summary>
    /// The light theme is the GitHub Light file that ships in <c>Assets/Themes</c>; the built-in
    /// Visual Studio Light stands in if that asset is missing, so a theme switch can never throw
    /// over a missing content file.
    /// </summary>
    private static Theme LoadLightTheme()
    {
        try
        {
            return LoadThemeFromPath(FileLoader.GetFullPath(LightThemePath));
        }
        catch (IOException)
        {
            return Theme.CreateFromRawTheme(Options.LoadTheme(ThemeName.VisualStudioLight), Options);
        }
    }

    /// <summary>Hex color of the active theme's editor background (the code surface).</summary>
    public static string GetBackground(bool isDark)
        => GetGuiColor(isDark, "editor.background") ?? (isDark ? "#1E1E1E" : "#FFFFFF");

    /// <summary>Hex color of the active theme's default text foreground.</summary>
    public static string GetForeground(bool isDark)
        => GetGuiColor(isDark, "editor.foreground") ?? (isDark ? "#D4D4D4" : "#1E1E1E");

    private static string? GetGuiColor(bool isDark, string key)
    {
        if (GetTheme(isDark).GetGuiColorDictionary().TryGetValue(key, out string? value))
        {
            return value;
        }

        return null;
    }

    private static Theme LoadThemeFromPath(string path)
    {
        using StreamReader reader = new(path);
        return Theme.CreateFromRawTheme(ThemeReader.ReadThemeSync(reader), Options);
    }

    private static IGrammar? GetGrammar(string scope)
    {
        lock (Gate)
        {
            if (GrammarCache.TryGetValue(scope, out IGrammar? cached))
            {
                return cached;
            }

            IGrammar? grammar = scope == MidlScope
                ? Registry.LoadGrammarFromPathSync(FileLoader.GetFullPath(MidlGrammarPath), 0, null)
                : Registry.LoadGrammar(scope);

            GrammarCache[scope] = grammar;
            return grammar;
        }
    }

    private static IEnumerable<string> SplitLines(string code)
    {
        int start = 0;
        for (int i = 0; i < code.Length; i++)
        {
            if (code[i] == '\n')
            {
                yield return code[start..i].TrimEnd('\r');
                start = i + 1;
            }
        }

        if (start < code.Length)
        {
            yield return code[start..].TrimEnd('\r');
        }
        else if (start == code.Length)
        {
            yield return string.Empty;
        }
    }
}
