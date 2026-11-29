using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using WinRT;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// Lays out a sample page: a fixed <see cref="SampleHeader"/> (source / package / jump-to-sample)
/// above a scrollable list of <see cref="SampleSection"/> blocks (markdown + live examples).
/// </summary>
public sealed partial class SectionList : UserControl
{
    private ExampleSection[] _examples = Array.Empty<ExampleSection>();

    public SectionList()
    {
        InitializeComponent();
        HeaderControl.SampleSelected += OnSampleSelected;
    }

    public static readonly DependencyProperty PageHeaderProperty = DependencyProperty.Register(
        nameof(PageHeader), typeof(SamplePageHeader), typeof(SectionList), new PropertyMetadata(null, OnPageHeaderChanged));

    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource), typeof(IReadOnlyList<SampleSection>), typeof(SectionList), new PropertyMetadata(null, OnItemsSourceChanged));

    public SamplePageHeader? PageHeader
    {
        get => (SamplePageHeader?)GetValue(PageHeaderProperty);
        set => SetValue(PageHeaderProperty, value);
    }

    public IReadOnlyList<SampleSection>? ItemsSource
    {
        get => (IReadOnlyList<SampleSection>?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    private static void OnPageHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var list = (SectionList)d;
        var header = (SamplePageHeader?)e.NewValue;
        list.HeaderControl.Title = header?.Title;
        list.HeaderControl.Description = header?.Description;
        list.HeaderControl.Source = header?.Source;
        list.HeaderControl.Packages = header?.Packages;
        list.UpdateHeaderVisibility();
    }

    private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var list = (SectionList)d;
        var sections = (SampleSection[])e.NewValue;
        list._examples = CollectExamples(sections);
        list.Root.ItemsSource = sections;
        list.HeaderControl.Samples = list._examples;
        list.UpdateHeaderVisibility();
    }

    [DynamicWindowsRuntimeCast(typeof(UIElement))]
    private void OnSampleSelected(object? sender, ExampleSection section)
    {
        ((UIElement)Root.ContainerFromItem(section))?.StartBringIntoView();
    }

    private void UpdateHeaderVisibility()
    {
        // Every sample page has a title, so the header always shows. The source/package buttons
        // and the "Go to sample" box hide themselves when they have no data.
        HeaderControl.Visibility = Visibility.Visible;
    }

    private static ExampleSection[] CollectExamples(IReadOnlyList<SampleSection>? sections)
    {
        if (sections is null)
        {
            return Array.Empty<ExampleSection>();
        }

        var list = new List<ExampleSection>();
        foreach (var section in sections)
        {
            if (section is ExampleSection example)
            {
                list.Add(example);
            }
        }

        return list.ToArray();
    }
}
