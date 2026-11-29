using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using Windows.System;

namespace XamlToolkit.WinUI.Gallery.Controls;

/// <summary>
/// A sample page's fixed header: the page title and description, a "Source code" link to the
/// component on GitHub, a "Package info" flyout whose NuGet package is a clickable link, and (for
/// pages with multiple examples) a "Go to sample" box that jumps to the picked example. Data comes
/// from a page-level <see cref="SamplePageHeader"/>; the example list is supplied by
/// <see cref="SectionList"/>.
/// </summary>
public sealed partial class SampleHeader : UserControl
{
    public SampleHeader()
    {
        InitializeComponent();
    }

    /// <summary>Raised when the user picks an example in the "Go to sample" box.</summary>
    public event EventHandler<ExampleSection>? SampleSelected;

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(SampleHeader), new PropertyMetadata(null, OnTitleChanged));

    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
        nameof(Description), typeof(string), typeof(SampleHeader), new PropertyMetadata(null, OnDescriptionChanged));

    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source), typeof(string), typeof(SampleHeader), new PropertyMetadata(null, OnSourceChanged));

    public static readonly DependencyProperty PackagesProperty = DependencyProperty.Register(
        nameof(Packages), typeof(IReadOnlyList<SamplePackageInfo>), typeof(SampleHeader), new PropertyMetadata(null, OnPackagesChanged));

    public static readonly DependencyProperty SamplesProperty = DependencyProperty.Register(
        nameof(Samples), typeof(IReadOnlyList<ExampleSection>), typeof(SampleHeader), new PropertyMetadata(null, OnSamplesChanged));

    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Description
    {
        get => (string?)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string? Source
    {
        get => (string?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public IReadOnlyList<SamplePackageInfo>? Packages
    {
        get => (IReadOnlyList<SamplePackageInfo>?)GetValue(PackagesProperty);
        set => SetValue(PackagesProperty, value);
    }

    public IReadOnlyList<ExampleSection>? Samples
    {
        get => (IReadOnlyList<ExampleSection>?)GetValue(SamplesProperty);
        set => SetValue(SamplesProperty, value);
    }

    private string? _sourceUrl;

    private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleHeader)d).TitleText.Text = (string?)e.NewValue ?? string.Empty;

    private static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((SampleHeader)d).DescriptionText.Text = (string?)e.NewValue ?? string.Empty;

    private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var header = (SampleHeader)d;
        header._sourceUrl = (string?)e.NewValue;
        header.SourceLinkButton.Visibility = string.IsNullOrEmpty(header._sourceUrl) ? Visibility.Collapsed : Visibility.Visible;
        header.UpdateLinksVisibility();
    }

    private static void OnPackagesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var header = (SampleHeader)d;
        header.PopulatePackages((IReadOnlyList<SamplePackageInfo>?)e.NewValue);
        header.UpdateLinksVisibility();
    }

    private static void OnSamplesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var header = (SampleHeader)d;
        var samples = (IReadOnlyList<ExampleSection>?)e.NewValue;
        header.SampleSelectionBox.ItemsSource = samples;
        header.SampleSelectionBox.Visibility = samples is { Count: > 1 } ? Visibility.Visible : Visibility.Collapsed;
        if (samples is { Count: > 0 })
        {
            header.SampleSelectionBox.SelectedIndex = 0;
        }
    }

    private void UpdateLinksVisibility()
    {
        LinksBar.Visibility = SourceLinkButton.Visibility == Visibility.Visible || PackageInfoButton.Visibility == Visibility.Visible
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void PopulatePackages(IReadOnlyList<SamplePackageInfo>? packages)
    {
        PackageList.Children.Clear();

        if (packages is null || packages.Count == 0)
        {
            PackageInfoButton.Visibility = Visibility.Collapsed;
            return;
        }

        PackageInfoButton.Visibility = Visibility.Visible;

        foreach (var package in packages)
        {
            var group = new StackPanel { Spacing = 4 };
            group.Children.Add(Caption("Namespace"));
            group.Children.Add(Value(package.Namespace ?? string.Empty));
            group.Children.Add(Caption("NuGet package"));

            if (!string.IsNullOrEmpty(package.Name))
            {
                var link = new HyperlinkButton
                {
                    Content = package.Name,
                    Padding = new Thickness(0),
                };
                link.Click += PackageLink_Click;
                group.Children.Add(link);
            }

            if (!string.IsNullOrEmpty(package.Version))
            {
                group.Children.Add(Caption("Version"));
                group.Children.Add(Value(package.Version!));
            }

            PackageList.Children.Add(group);
        }
    }

    private static TextBlock Caption(string text) => new()
    {
        Text = text,
        FontSize = 12,
        Opacity = 0.7,
    };

    private static TextBlock Value(string text) => new()
    {
        Text = text,
        FontFamily = new FontFamily("Consolas"),
        IsTextSelectionEnabled = true,
    };

    private void SampleSelectionBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox { SelectedItem: ExampleSection section })
        {
            SampleSelected?.Invoke(this, section);
        }
    }

    private async void SourceLink_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_sourceUrl))
        {
            return;
        }

        await Launcher.LaunchUriAsync(new Uri(_sourceUrl));
    }

    private async void PackageLink_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton { Content: string name })
        {
            await Launcher.LaunchUriAsync(new Uri($"https://www.nuget.org/packages/{name}"));
        }
    }
}
