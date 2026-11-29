using Microsoft.UI.Xaml;
using System;
using System.IO;
using System.Runtime.InteropServices;
using XamlToolkit.WinUI.Gallery.Helpers;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace XamlToolkit.WinUI.Gallery
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        public static MainWindow MainWindow { get; private set; } = null!;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            UnhandledException += App_UnhandledException;
        }

        private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "UnhandledException.txt");

            using var writer = new StreamWriter(path, false);

            writer.WriteLine($"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
            writer.WriteLine($"Process: {Environment.ProcessPath}");
            writer.WriteLine($"ProcessId: {Environment.ProcessId}");
            writer.WriteLine($"CommandLine: {Environment.CommandLine}");
            writer.WriteLine($"CurrentDirectory: {Environment.CurrentDirectory}");
            writer.WriteLine($"OS: {Environment.OSVersion}");
            writer.WriteLine($"64-bit OS: {Environment.Is64BitOperatingSystem}");
            writer.WriteLine($"64-bit Process: {Environment.Is64BitProcess}");
            writer.WriteLine($"CLR: {Environment.Version}");
            writer.WriteLine();
            writer.WriteLine("========== Exception ==========");
            writer.WriteLine(e.Exception.ToString());
            writer.WriteLine();
            writer.Flush();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            MainWindow = new MainWindow();
    
            // Restore the saved app theme before the window becomes visible.
            MainWindow.ApplyTheme(SettingsHelper.Current.SelectedAppTheme);

            MainWindow.ApplyNavigationDisplayMode(SettingsHelper.Current.IsLeftMode);
            MainWindow.ApplyBackdrop(SettingsHelper.Current.SelectedBackdrop);

            MainWindow.Activate();
        }
    }
}
