using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using System.ComponentModel;
using System.Windows.Input;

namespace XamlToolkit.WinUI.Gallery.Samples.Behaviors;

public sealed partial class KeyDownTriggerBehaviorExample : UserControl, INotifyPropertyChanged
{
    public KeyDownTriggerBehaviorExample()
    {
        InitializeComponent();
        IncrementCommand = new RelayCommand(() => Count++);
        Unloaded += KeyDownTriggerBehaviorExample_Unloaded;
    }

    private void KeyDownTriggerBehaviorExample_Unloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        IncrementCommand = null!;
        Bindings.StopTracking();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ICommand IncrementCommand
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IncrementCommand)));
            }
        }
    }

    public int Count
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            }
        }
    }
}
