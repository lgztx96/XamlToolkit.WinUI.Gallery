using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using WinRT;
using XamlToolkit.WinUI.Interactivity;

namespace XamlToolkit.WinUI.Gallery.Samples.Interactivity;

/// <summary>
/// A custom behavior that lets its associated element be dragged around its parent
/// using pointer input. This mirrors how you implement <see cref="IBehavior"/> from
/// scratch — see the sample's C++ and IDL snippets for the native equivalent.
/// </summary>
public sealed partial class DragPositionBehavior : DependencyObject, IBehavior
{
    private UIElement? _parent;
    private Point _previousPoint;
    private uint _pointerId;

    public DependencyObject AssociatedObject { get; private set; } = null!;

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    public void Attach(DependencyObject associatedObject)
    {
        if (associatedObject == AssociatedObject)
        {
            return;
        }

        AssociatedObject = associatedObject;

        if (AssociatedObject is FrameworkElement element)
        {
            element.PointerPressed += OnPointerPressed;
            element.PointerReleased += OnPointerReleased;
        }
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    public void Detach()
    {
        if (AssociatedObject is FrameworkElement element)
        {
            element.PointerPressed -= OnPointerPressed;
            element.PointerReleased -= OnPointerReleased;
        }

        if (_parent is not null)
        {
            _parent.PointerMoved -= OnPointerMoved;
        }

        _parent = null;
        AssociatedObject = null!;
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    [DynamicWindowsRuntimeCast(typeof(TranslateTransform))]
    [DynamicWindowsRuntimeCast(typeof(UIElement))]
    private void OnPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (AssociatedObject is not FrameworkElement element || element.Parent is not UIElement parent)
        {
            return;
        }

        _parent = parent;
        _pointerId = e.Pointer.PointerId;
        _previousPoint = e.GetCurrentPoint(_parent).Position;

        if (element.RenderTransform is not TranslateTransform)
        {
            element.RenderTransform = new TranslateTransform();
        }

        _parent.PointerMoved += OnPointerMoved;
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    [DynamicWindowsRuntimeCast(typeof(TranslateTransform))]
    private void OnPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (e.Pointer.PointerId != _pointerId ||
            AssociatedObject is not FrameworkElement element ||
            element.RenderTransform is not TranslateTransform transform ||
            _parent is null)
        {
            return;
        }

        Point position = e.GetCurrentPoint(_parent).Position;
        transform.X += position.X - _previousPoint.X;
        transform.Y += position.Y - _previousPoint.Y;
        _previousPoint = position;
    }

    private void OnPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        if (e.Pointer.PointerId != _pointerId || _parent is null)
        {
            return;
        }

        _parent.PointerMoved -= OnPointerMoved;
        _parent = null;
    }
}
