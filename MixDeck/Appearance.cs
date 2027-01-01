using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using static MixDeck.L;

namespace MixDeck;

internal static class Appearance
{
    internal static string Normalize(string? mode) => mode is "light" or "dark" ? mode : "system";

    static bool WindowsLight()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is not 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return true;
        }
    }

    internal static void Apply(string? mode)
    {
        bool light = Normalize(mode) switch { "light" => true, "dark" => false, _ => WindowsLight() };
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var name = light ? "Themes/Light.xaml" : "Themes/Dark.xaml";
        if (dictionaries[0].Source?.OriginalString.EndsWith(name, StringComparison.Ordinal) == true) return;
        dictionaries[0] = new ResourceDictionary { Source = new Uri("/MixDeck;component/" + name, UriKind.Relative) };
    }

    // Windows broadcasts WM_SETTINGCHANGE for the app colour preference. Coalesce
    // notifications and resolve it on this window's UI thread, including during dialogs.
    internal static void Watch(Window window, Func<string> mode, Action refresh)
    {
        HwndSource? source = null;
        bool pending = false;
        IntPtr Hook(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if ((message is 0x001A or 0x031A or 0x0320) && mode() == "system" && !pending)
            {
                pending = true;
                window.Dispatcher.InvokeAsync(() =>
                {
                    pending = false;
                    if (source is { IsDisposed: false } && mode() == "system") refresh();
                }, DispatcherPriority.Background);
            }
            return IntPtr.Zero;
        }
        window.SourceInitialized += (_, _) =>
        {
            source = HwndSource.FromHwnd(new System.Windows.Interop.WindowInteropHelper(window).Handle);
            source?.AddHook(Hook);
        };
        window.Closed += (_, _) =>
        {
            if (source is { IsDisposed: false }) source.RemoveHook(Hook);
            source = null;
        };
    }

    // Startup and setup failures have no main-window overlay to host them.
    internal static void Notice(string message, string? selected = null)
    {
        string mode = Normalize(selected ?? Options.Read().Theme);
        Apply(mode);
        var app = Application.Current;
        var previousMode = app.ShutdownMode;
        if (app.MainWindow == null) app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        try
        {
            var dialog = new Window
            {
                Title = "MixDeck", WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, SizeToContent = SizeToContent.Height,
                Width = Math.Min(460, SystemParameters.WorkArea.Width - 16), FontSize = 14,
                FontFamily = new FontFamily("Segoe UI"), UseLayoutRounding = true
            };
            dialog.SetResourceReference(Control.BackgroundProperty, "DialogFace");
            dialog.SetResourceReference(Control.ForegroundProperty, "Fg");
            Watch(dialog, () => mode, () => Apply(mode));
            var content = new StackPanel();
            var header = new TextBlock { Text = "MixDeck", FontWeight = FontWeights.SemiBold, FontSize = 21 };
            header.MouseLeftButtonDown += (_, _) => dialog.DragMove();
            content.Children.Add(header);
            content.Children.Add(new ScrollViewer
            {
                Margin = new Thickness(0, 14, 0, 20), MaxHeight = Math.Max(70, SystemParameters.WorkArea.Height - 200),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, LineHeight = 22 }
            });
            var close = new Button
            {
                Content = T("Close"), HorizontalAlignment = HorizontalAlignment.Right,
                IsCancel = true, IsDefault = true, MinWidth = 94, Style = (Style)app.FindResource("Primary")
            };
            close.Click += (_, _) => dialog.Close();
            content.Children.Add(close);
            var border = new Border { Child = content, Padding = new Thickness(25), BorderThickness = new Thickness(1) };
            border.SetResourceReference(Border.BorderBrushProperty, "PopupEdge");
            dialog.Content = border;
            dialog.ShowDialog();
        }
        finally { app.ShutdownMode = previousMode; }
    }
}
