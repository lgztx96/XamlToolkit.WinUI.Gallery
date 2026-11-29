using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;

namespace XamlToolkit.WinUI.Gallery.Pages;

public sealed partial class HomePage : Page
{
    public List<SampleGroup> Groups { get; }

    public HomePage()
    {
        // Populate the bindable data before InitializeComponent so x:Bind can pick it up.
        Groups = SampleRegistry.Samples
            .GroupBy(static s => s.Category, StringComparer.OrdinalIgnoreCase)
            .OrderBy(static g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Select(static g => new SampleGroup(
                g.Key,
                 g
                 .OrderBy(static s => s.Order)
                 .ThenBy(static s => s.Title, StringComparer.OrdinalIgnoreCase)
                 .ToList()))
            .ToList();

        InitializeComponent();
    }

    private void OnSampleCardClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is SampleInfo info)
        {
            App.MainWindow.NavigateToSample(info);
        }
    }
}
