#if XAMLTOOLKIT_STATIC_LIBS
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace XamlToolkit.WinUI.Gallery;

internal static unsafe partial class StaticActivation
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        WinRT.ActivationFactory.ActivationHandler = Activate;
    }

    private static IntPtr Activate(string typeName, Guid iid)
    {
        IntPtr factory = FindFactory(typeName);
        if (factory == IntPtr.Zero)
        {
            return IntPtr.Zero;
        }

        Guid requested = iid;
        int hr = Marshal.QueryInterface(factory, in requested, out IntPtr result);
        Marshal.Release(factory);
        return hr < 0 ? IntPtr.Zero : result;
    }

    private static IntPtr FindFactory(string typeName)
    {
        int component;

        if (typeName.StartsWith("XamlToolkit.Labs.WinUI.", StringComparison.Ordinal))
        {
            component = 8;
        }
        else if (!typeName.StartsWith("XamlToolkit.WinUI.", StringComparison.Ordinal) ||
                 typeName.StartsWith("XamlToolkit.WinUI.Markdown.", StringComparison.Ordinal) ||
                 typeName.StartsWith("XamlToolkit.WinUI.Rive.", StringComparison.Ordinal))
        {
            return IntPtr.Zero;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Controls.", StringComparison.Ordinal))
        {
            component = 7;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Media.", StringComparison.Ordinal))
        {
            component = 6;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Behaviors.", StringComparison.Ordinal))
        {
            component = 5;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Animations.", StringComparison.Ordinal))
        {
            component = 4;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Interactivity.", StringComparison.Ordinal))
        {
            component = 3;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Converters.", StringComparison.Ordinal))
        {
            component = 2;
        }
        else if (typeName.StartsWith("XamlToolkit.WinUI.Helpers.", StringComparison.Ordinal))
        {
            component = 1;
        }
        else
        {
            component = 0;
        }

        fixed (char* name = typeName)
        {
            nuint length = (nuint)typeName.Length;
            return component switch
            {
                8 => xamltoolkit_labs_winui_get_activation_factory(name, length),
                7 => xamltoolkit_winui_controls_get_activation_factory(name, length),
                6 => xamltoolkit_winui_media_get_activation_factory(name, length),
                5 => xamltoolkit_winui_behaviors_get_activation_factory(name, length),
                4 => xamltoolkit_winui_animations_get_activation_factory(name, length),
                3 => xamltoolkit_winui_interactivity_get_activation_factory(name, length),
                2 => xamltoolkit_winui_converters_get_activation_factory(name, length),
                1 => xamltoolkit_winui_helpers_get_activation_factory(name, length),
                _ => xamltoolkit_winui_get_activation_factory(name, length),
            };
        }
    }

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_helpers_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_helpers_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_converters_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_converters_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_interactivity_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_interactivity_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_animations_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_animations_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_behaviors_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_behaviors_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_media_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_media_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_winui_controls_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_winui_controls_get_activation_factory(char* name, nuint length);

    [LibraryImport("__Internal", EntryPoint = "xamltoolkit_labs_winui_get_activation_factory")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    private static partial IntPtr xamltoolkit_labs_winui_get_activation_factory(char* name, nuint length);
}
#endif
