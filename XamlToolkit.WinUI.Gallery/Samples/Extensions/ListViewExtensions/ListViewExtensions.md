The `ListViewExtensions` class provide a lightweight way to extend every control that inherits the [ListViewBase](https://learn.microsoft.com/uwp/api/Windows.UI.Xaml.Controls.ListViewBase) class with attached properties. This means that all the extensions in this class can apply to both [`ListView`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.listview), [`GridView`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.gridview) and other controls.

## AlternateColor

The `AlternateColor` property provides a way to assign a background color to every other item.

> [!WARNING]
> The [ContainerContentChanging](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.listviewbase#Windows_UI_Xaml_Controls_ListViewBase_ContainerContentChanging) event used for this extension to work, will not be raised when the [`ItemsPanel`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.itemscontrol.itemspanel) is replaced with another type of panel than [`ItemsStackPanel`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.itemsstackpanel) or [`ItemsWrapGrid`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.itemswrapgrid).

Here is how this property can be used in XAML:

```xaml
<ListView
    ui:ListViewExtensions.AlternateColor="Silver"
    ItemsSource="{x:Bind MainViewModel.Items, Mode=OneWay}" />
```

## AlternateItemTemplate

The `AlternateItemTemplate` property provides a way to assign an alternate [DataTemplate](https://learn.microsoft.com/uwp/api/windows.ui.xaml.datatemplate) to every other item. It is also possible to combine with the `AlternateColor` property.

```xaml
<Page xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      xmlns:ui="using:XamlToolkit.WinUI">

    <Page.Resources>
        <DataTemplate x:Name="NormalTemplate">
            <TextBlock Text="{Binding}" Foreground="Green" />
        </DataTemplate>

        <DataTemplate x:Name="AlternateTemplate">
            <TextBlock Text="{Binding}" Foreground="Orange" />
        </DataTemplate>
    </Page.Resources>

    <ListView
        ItemTemplate="{StaticResource NormalTemplate}"
        ui:ListViewExtensions.AlternateItemTemplate="{StaticResource AlternateTemplate}"
        ItemsSource="{x:Bind MainViewModel.Items, Mode=OneWay}" />
</Page>
```

## Command

`ListViewExtensions` provides an extension method that allow attaching an [ICommand](https://learn.microsoft.com/uwp/api/Windows.UI.Xaml.Input.ICommand) to handle `ListViewBase` item interaction by means of [`ItemClick`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.listviewbase#Windows_UI_Xaml_Controls_ListViewBase_ItemClick) event.

> [!IMPORTANT]
> ListViewBase [`IsItemClickEnabled`](https://learn.microsoft.com/uwp/api/windows.ui.xaml.controls.listviewbase#Windows_UI_Xaml_Controls_ListViewBase_IsItemClickEnabled) must be set to `true`.

Here is how this property can be used in XAML:

```xaml
<ListView
    ui:ListViewExtensions.Command="{x:Bind MainViewModel.ItemSelectedCommand, Mode=OneWay}"
    IsItemClickEnabled="True"
    ItemsSource="{x:Bind MainViewModel.Items, Mode=OneWay}"
    SelectionMode="None" />
```

## ItemContainerStretchDirection

The `ItemContainerStretchDirection` property provides a way to stretch the `ItemContainer` in horizontal, vertical or both ways. The allowed values are items from the `ItemContainerStretchDirection` type.

```xaml
<ListView
    ui:ListViewExtensions.ItemContainerStretchDirection="Horizontal"
    ItemsSource="{x:Bind MainViewModel.Items, Mode=OneWay}" />
```

## SmoothScrollIntoView

`SmoothScrollIntoViewWithIndexAsync` (and the item variant) scrolls a list so the selected item animates into view, with a configurable `ScrollItemPlacement`:

```csharp
// Scrolling with an index
await ListViewExtensions.SmoothScrollIntoViewWithIndexAsync(listView, index, ScrollItemPlacement.Center, false, true, 0, 0);

// Scrolling with an item
await ListViewExtensions.SmoothScrollIntoViewWithItemAsync(listView, item, ScrollItemPlacement.Center, false, true, 0, 0);
```

This is commonly used to keep the selected item centered.
