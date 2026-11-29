using System;
using System.IO;

namespace XamlToolkit.WinUI.Gallery.Helpers;

internal class AssetHelper
{
    public static Uri ConvertAssetUri(string uriString)
    {
        var uri = new Uri(uriString);

        if (NativeMethods.IsAppPackaged)
            return uri;

        if (uri.Scheme.Equals("ms-appx", StringComparison.OrdinalIgnoreCase))
        {
            var relativePath = uri.AbsolutePath.TrimStart('/');
            var filePath = Path.Combine(AppContext.BaseDirectory, relativePath);

            return new Uri(filePath);
        }

        return uri;
    }

    public static string ConvertAssetPath(string uriString)
    {
        if (NativeMethods.IsAppPackaged)
            return uriString;

        var uri = new Uri(uriString);

        if (uri.Scheme.Equals("ms-appx", StringComparison.OrdinalIgnoreCase))
        {
            var relativePath = uri.AbsolutePath.TrimStart('/');
            var filePath = Path.Combine(AppContext.BaseDirectory, relativePath);

            return new Uri(filePath).AbsoluteUri;
        }

        return uriString;
    }
}
