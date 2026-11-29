using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using System;

namespace XamlToolkit.WinUI.Gallery.Samples.Extensions;

[SampleChoiceOption("Cursor", "Arrow", "Cross", "Hand", "Help", "IBeam", "SizeAll", "SizeNortheastSouthwest", "SizeNorthSouth", "SizeNorthwestSoutheast", "SizeWestEast", "UniversalNo", "UpArrow", "Wait", "Pin", "Person", "AppStarting", Title = "Cursor")]
public sealed partial class CursorExample : UserControl
{
    partial void InitializeSampleOptions()
    {
        InitializeComponent();
        Unloaded += static (s, _) => ((CursorExample)s).Bindings.StopTracking();
    }

    public static InputSystemCursorShape ConvertStringToCursor(string value) => value switch
    {
        "Arrow" => InputSystemCursorShape.Arrow,
        "Cross" => InputSystemCursorShape.Cross,
        "Hand" => InputSystemCursorShape.Hand,
        "Help" => InputSystemCursorShape.Help,
        "IBeam" => InputSystemCursorShape.IBeam,
        "SizeAll" => InputSystemCursorShape.SizeAll,
        "SizeNortheastSouthwest" => InputSystemCursorShape.SizeNortheastSouthwest,
        "SizeNorthSouth" => InputSystemCursorShape.SizeNorthSouth,
        "SizeNorthwestSoutheast" => InputSystemCursorShape.SizeNorthwestSoutheast,
        "SizeWestEast" => InputSystemCursorShape.SizeWestEast,
        "UniversalNo" => InputSystemCursorShape.UniversalNo,
        "UpArrow" => InputSystemCursorShape.UpArrow,
        "Wait" => InputSystemCursorShape.Wait,
        "Pin" => InputSystemCursorShape.Pin,
        "Person" => InputSystemCursorShape.Person,
        "AppStarting" => InputSystemCursorShape.AppStarting,
        _ => throw new ArgumentException($"Invalid Cursor value: {value}")
    };
}
