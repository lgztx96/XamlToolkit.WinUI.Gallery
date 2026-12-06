using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;
using WinRT;

namespace XamlToolkit.WinUI.Gallery.Pages;

public sealed partial class HomePage : Page
{
    /// <summary>
    /// Flat, category-sorted list consumed by the page's ItemsRepeater. A single
    /// virtualizing layout (the same pattern as the WinUI Gallery's AllControlsPage)
    /// creates only the visible sample cards.
    /// </summary>
    public List<SampleInfo> Samples { get; }

    public HomePage()
    {
        // Populate the bindable data before InitializeComponent so x:Bind can pick it up.
        Samples = SampleRegistry.Samples
            .OrderBy(static s => s.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(static s => s.Order)
            .ThenBy(static s => s.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        InitializeComponent();

        // Keep Home out of the page cache: it is rebuilt on each return from a sample.
        NavigationCacheMode = NavigationCacheMode.Disabled;
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private void OnSampleCardClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: SampleInfo info })
        {
            App.MainWindow.NavigateToSample(info);
        }
    }
}
