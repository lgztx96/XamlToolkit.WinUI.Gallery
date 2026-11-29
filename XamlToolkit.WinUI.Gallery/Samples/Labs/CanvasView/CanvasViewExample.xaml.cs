using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.ComponentModel;

namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

public sealed partial class CanvasViewExample : UserControl
{
    public CanvasViewExample()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((CanvasViewExample)s).Bindings.StopTracking();
    }

    public List<ObservableRect> Rectangles { get; } =
    [
        new(100, 50, 200, 50),
        new(300, 150, 75, 75),
        new(200, 250, 100, 100),
    ];
}

[Windows.UI.Xaml.Data.Bindable]
public partial class ObservableRect : DependencyObject, INotifyPropertyChanged
{
    public ObservableRect(double left, double top, double width, double height)
    {
        Left = left;
        Top = top;
        Width = width;
        Height = height;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public double Left
    {
        get => (double)GetValue(LeftProperty);
        set => SetValue(LeftProperty, value);
    }

    public static readonly DependencyProperty LeftProperty =
        DependencyProperty.Register(nameof(Left), typeof(double), typeof(ObservableRect), new PropertyMetadata(0.0, OnPositionChanged));

    public double Top
    {
        get => (double)GetValue(TopProperty);
        set => SetValue(TopProperty, value);
    }

    public static readonly DependencyProperty TopProperty =
        DependencyProperty.Register(nameof(Top), typeof(double), typeof(ObservableRect), new PropertyMetadata(0.0, OnPositionChanged));

    public double Width
    {
        get => (double)GetValue(WidthProperty);
        set => SetValue(WidthProperty, value);
    }

    public static readonly DependencyProperty WidthProperty =
        DependencyProperty.Register(nameof(Width), typeof(double), typeof(ObservableRect), new PropertyMetadata(0.0));

    public double Height
    {
        get => (double)GetValue(HeightProperty);
        set => SetValue(HeightProperty, value);
    }

    public static readonly DependencyProperty HeightProperty =
        DependencyProperty.Register(nameof(Height), typeof(double), typeof(ObservableRect), new PropertyMetadata(0.0));

    public string Label => $"({Left:0}, {Top:0})";

    private static void OnPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ObservableRect rect)
        {
            rect.PropertyChanged?.Invoke(rect, new PropertyChangedEventArgs(nameof(Label)));
        }
    }
}
