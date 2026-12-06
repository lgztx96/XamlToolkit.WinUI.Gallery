using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;
using WinRT;
using XamlToolkit.WinUI.Gallery.Helpers;

namespace XamlToolkit.WinUI.Gallery;

public sealed partial class MainWindow : Window
{
    private const string HomeTag = "__home__";

    private SampleInfo? _currentSample;

    public MainWindow()
    {
        InitializeComponent();

        // Keep only the page currently in the visual tree. A cached HomePage keeps its
        // ItemsRepeater cards and their x:Bind objects (plus the native visual tree) alive,
        // which hides whether a sample page actually leaked.
        ContentFrame.CacheSize = 0;

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        RootGrid.ActualThemeChanged += OnActualThemeChanged;

        BuildNavigationMenu();
        NavigateHome();
    }

    private void OnActualThemeChanged(FrameworkElement sender, object args)
    {
        TitleBarHelper.ApplySystemThemeToCaptionButtons(this, sender.ActualTheme);
    }

    public void ApplyNavigationDisplayMode(bool isLeftMode)
    {
        NavView.PaneDisplayMode = isLeftMode
            ? NavigationViewPaneDisplayMode.Auto
            : NavigationViewPaneDisplayMode.Top;
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    public void ApplyTheme(ElementTheme theme)
    {
        if (Content is FrameworkElement root)
        {
            root.RequestedTheme = theme;
        }

        TitleBarHelper.ApplySystemThemeToCaptionButtons(this, RootGrid.ActualTheme);
    }

    public void ApplyBackdrop(BackdropType type)
    {
        SystemBackdrop = type switch
        {
            BackdropType.Mica => new MicaBackdrop(),
            BackdropType.MicaAlt => new MicaBackdrop { Kind = MicaKind.BaseAlt },
            BackdropType.Acrylic => new DesktopAcrylicBackdrop(),
            _ => null,
        };
    }

    private void BuildNavigationMenu()
    {
        NavView.MenuItems.Clear();

        NavView.MenuItems.Add(new NavigationViewItem
        {
            Content = "Home",
            Icon = new SymbolIcon(Symbol.Home),
            Tag = HomeTag,
        });

        foreach (var group in SampleRegistry.Samples
                     .GroupBy(static s => s.Category, StringComparer.OrdinalIgnoreCase)
                     .OrderBy(static g => g.Key, StringComparer.OrdinalIgnoreCase))
        {
            var samples = group.OrderBy(static s => s.Order)
                               .ThenBy(static s => s.Title, StringComparer.OrdinalIgnoreCase)
                               .ToList();

            if (samples.Count == 1)
            {
                NavView.MenuItems.Add(new NavigationViewItem
                {
                    Content = samples[0].Title,
                    Icon = new FontIcon { Glyph = GetCategoryGlyph(group.Key) },
                    Tag = samples[0],
                });
                continue;
            }

            var categoryItem = new NavigationViewItem
            {
                Content = group.Key,
                Icon = new FontIcon { Glyph = GetCategoryGlyph(group.Key) },
            };

            foreach (var sample in samples)
            {
                var navItem = new NavigationViewItem
                {
                    Content = sample.Title,
                    Tag = sample,
                };

                if (!string.IsNullOrEmpty(sample.Icon))
                {
                    navItem.Icon = SampleIconFactory.CreateIconElement(sample.Icon);
                }

                categoryItem.MenuItems.Add(navItem);
            }

            NavView.MenuItems.Add(categoryItem);
        }
    }

    private static string GetCategoryGlyph(string category) => category switch
    {
        "Controls" => "\uE8A9",
        "Converters" => "\uE955",
        "Interactivity" => "\uE945",
        "Triggers" => "\uE909",
        "Animations" => "\uE768",
        "Media" => "\uEB9F",
        "Behaviors" => "\uE8AB",
        "Labs" => "\uF196",
        _ => "\uE8A9",
    };

    [DynamicWindowsRuntimeCast(typeof(NavigationViewItem))]
    public void NavigateHome()
    {
        if (ContentFrame.CurrentSourcePageType != typeof(Pages.HomePage))
        {
            ContentFrame.Navigate(typeof(Pages.HomePage));
        }

        // Home is the root of the gallery; drop descriptors/transition state from old pages.
        ContentFrame.BackStack.Clear();
        _currentSample = null;

        foreach (var item in NavView.MenuItems)
        {
            if (item is NavigationViewItem navItem && navItem.Tag is string tag && tag == HomeTag)
            {
                NavView.SelectedItem = navItem;
                navItem.StartBringIntoView();
                break;
            }
        }
    }

    [DynamicWindowsRuntimeCast(typeof(NavigationViewItem))]
    private void OnNavViewSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            if (ContentFrame.CurrentSourcePageType != typeof(Pages.SettingsPage))
            {
                ContentFrame.Navigate(typeof(Pages.SettingsPage));
            }

            _currentSample = null;
            return;
        }

        if (args.SelectedItem is not NavigationViewItem navItem)
        {
            return;
        }

        if (navItem.Tag is SampleInfo info)
        {
            if (!ReferenceEquals(_currentSample, info))
            {
                ContentFrame.Navigate(typeof(Page), info);
                _currentSample = info;
            }
        }
        else if (navItem.Tag is string tag && tag == HomeTag)
        {
            if (ContentFrame.CurrentSourcePageType != typeof(Pages.HomePage))
            {
                ContentFrame.Navigate(typeof(Pages.HomePage));
            }

            ContentFrame.BackStack.Clear();
            _currentSample = null;
        }
    }

    private void OnNavViewBackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
    {
        if (ContentFrame.CanGoBack)
        {
            ContentFrame.GoBack();
        }
    }

    [DynamicWindowsRuntimeCast(typeof(Page))]
    private void OnContentFrameNavigated(object sender, NavigationEventArgs e)
    {
        if (e.Content is Page page && e.Parameter is SampleInfo info)
        {
            page.Content = info.Factory();
            _currentSample = info;
        }
        else
        {
            _currentSample = null;
        }
    }

    private void OnPaneDisplayModeChanged(NavigationView sender, NavigationViewDisplayModeChangedEventArgs args)
    {
        if (sender.PaneDisplayMode == NavigationViewPaneDisplayMode.Top)
        {
            AppTitleBar.IsPaneToggleButtonVisible = false;
        }
        else
        {
            AppTitleBar.IsPaneToggleButtonVisible = true;
        }
    }

    private void OnSearchBoxTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
        {
            return;
        }

        string query = sender.Text.Trim();
        if (query.Length == 0)
        {
            sender.ItemsSource = null;
            return;
        }

        string[] tokens = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<SearchResult> results = SampleRegistry.Samples
            .Where(sample => tokens.All(token => Matches(sample, token)))
            .OrderBy(sample => !sample.Title.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            .ThenBy(sample => sample.Title, StringComparer.OrdinalIgnoreCase)
            .Select(sample => new SearchResult(sample.Title, sample))
            .ToList();

        if (results.Count == 0)
        {
            results.Add(new SearchResult("No results found", null));
        }

        sender.ItemsSource = results;
    }

    private static bool Matches(SampleInfo sample, string token)
    {
        return sample.Title.Contains(token, StringComparison.OrdinalIgnoreCase)
            || sample.Description.Contains(token, StringComparison.OrdinalIgnoreCase)
            || sample.Category.Contains(token, StringComparison.OrdinalIgnoreCase)
            || sample.ApiNamespace.Contains(token, StringComparison.OrdinalIgnoreCase);
    }

    private void OnSearchBoxQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        if (args.ChosenSuggestion is SearchResult { Sample: { } chosen })
        {
            NavigateToSample(chosen);
            return;
        }

        string query = args.QueryText?.Trim() ?? string.Empty;
        if (query.Length == 0)
        {
            return;
        }

        var match = SampleRegistry.Samples.FirstOrDefault(sample =>
            sample.Title.Contains(query, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            NavigateToSample(match);
        }
    }

    [DynamicWindowsRuntimeCast(typeof(NavigationViewItem))]
    public void NavigateToSample(SampleInfo info)
    {
        if (!ReferenceEquals(_currentSample, info))
        {
            ContentFrame.Navigate(typeof(Page), info);
            _currentSample = info;
        }

        foreach (var topLevel in NavView.MenuItems)
        {
            if (topLevel is not NavigationViewItem categoryItem)
            {
                continue;
            }

            // 单样本分类是叶子项，Tag 直接挂在顶层项上。
            if (ReferenceEquals(categoryItem.Tag, info))
            {
                NavView.SelectedItem = categoryItem;
                categoryItem.StartBringIntoView();
                return;
            }

            foreach (var child in categoryItem.MenuItems)
            {
                if (child is NavigationViewItem navItem && ReferenceEquals(navItem.Tag, info))
                {
                    categoryItem.IsExpanded = true;
                    NavView.UpdateLayout();
                    NavView.SelectedItem = navItem;
                    navItem.StartBringIntoView();
                    return;
                }
            }
        }
    }

    private void OnTitleBarPaneToggleRequested(TitleBar sender, object args)
    {
        NavView.IsPaneOpen = !NavView.IsPaneOpen;
    }

    private void OnTitleBarBackRequested(TitleBar sender, object args)
    {
        if (this.ContentFrame.CanGoBack)
        {
            this.ContentFrame.GoBack();
        }
    }

    private void OnGcButtonClick(object sender, RoutedEventArgs e)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
}

[Microsoft.UI.Xaml.Data.Bindable]
public sealed partial class SearchResult(string display, SampleInfo? sample)
{
    public string Display { get; set; } = display;

    public SampleInfo? Sample { get; set; } = sample;

    public override string ToString() => Display;
}
