Adorners allow a developer to overlay any content on top of another UI element in a separate layer
that resides on top of everything else.

## Background

Adorners originally existed in WPF as an extension part of the framework. You can read more about
how they worked in WPF [here](https://learn.microsoft.com/dotnet/desktop/wpf/controls/adorners-overview).

### Without Adorners

Imagine a scenario where you have a button or tab that checks a user's e-mail, and you'd like it to
display the number of new e-mails that have arrived.

You could try and incorporate an `InfoBadge` into your Visual Tree in order to display this as part
of your icon, but that requires you to modify quite a bit of your content. It also, by default, gets
confined to the perimeter of the button and clipped.

### With Adorners

However, with an Adorner instead, you can abstract this behavior from the content of your control.
You can even more easily place the notification outside the bounds of the original element.

Adorners react to more dynamic content too: the animated `InfoBadge` example leverages XAML
animations and data binding alongside the XAML-based Adorner with a `TabViewItem` which can also move
or disappear.

## Highlight Example

Adorners can be used in a variety of scenarios. For instance, you may want to highlight an element to
show its alignment to other elements in a creativity app. Adorners are sized and positioned directly
atop the adorned element, which allows relative positioning of elements within the context of the
Adorner's visuals in relation to the adorned element itself.

## ResizeElementAdorner

The `ResizeElementAdorner` provides resizing functionality to any `FrameworkElement`. It can be
attached to any element and displayed to allow a user to resize the adorned element by dragging the
resize handles, for example within a `Canvas` layout control.
