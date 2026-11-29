using System;
using System.IO;

namespace XamlToolkit.WinUI.Gallery;

/// <summary>
/// Loads text content (e.g. sample code snippets) that ships alongside the app.
/// Content files are resolved from the app base directory whether the app runs
/// packaged (MSIX) or unpackaged.
/// </summary>
public static class FileLoader
{
    public static string ReadText(string relativePath) => File.ReadAllText(GetFullPath(relativePath));

    /// <summary>Resolves a content-relative path to an absolute file path.</summary>
    public static string GetFullPath(string relativePath)
    {
        string normalized = relativePath.Replace('/', Path.DirectorySeparatorChar);

        foreach (string baseDir in BaseDirectories())
        {
            string candidate = Path.Combine(baseDir, normalized);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException("Content file not found: " + relativePath, relativePath);
    }

    private static string[] BaseDirectories()
    {
        return
        [
            AppContext.BaseDirectory,
            Environment.CurrentDirectory,
        ];
    }
}
