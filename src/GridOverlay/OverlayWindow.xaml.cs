using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace GridOverlay;

public partial class OverlayWindow : Window
{
    private const int HotkeyShowHide = 1;
    private const int HotkeyNextRatio = 2;
    private const int HotkeyLock = 3;

    private readonly OverlaySettings settings;
    private HwndSource? source;
    private IntPtr handle;
    private bool initialized;

    public OverlayWindow()
    {
        InitializeComponent();
        settings = OverlaySettings.Load();
        ConfigureFromSettings();
        SourceInitialized += OnSourceInitialized;
        Closing += (_, _) => SaveSettings();
        LocationChanged += (_, _) => SaveWindowBounds();
        SizeChanged += (_, _) => SaveWindowBounds();
    }

    private void ConfigureFromSettings()
    {
        Width = settings.Width;
        Height = settings.Height;
        if (!double.IsNaN(settings.Left) && !double.IsNaN(settings.Top))
        {
            Left = settings.Left;
            Top = settings.Top;
            WindowStartupLocation = WindowStartupLocation.Manual;
        }
        else
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        AspectRatioBox.ItemsSource = AspectRatio.Presets.Select(r => r.Name);
        AspectRatioBox.SelectedIndex = Math.Clamp(settings.AspectRatioIndex, 0, AspectRatio.Presets.Length - 1);
        ColorBox.Text = settings.GridColor;
        ThicknessSlider.Value = settings.LineThickness;
        OpacitySlider.Value = settings.LineOpacity;
        initialized = true;
        ApplySettings();
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        handle = new WindowInteropHelper(this).Handle;
        source = HwndSource.FromHwnd(handle);
        source?.AddHook(WndProc);

        var style = NativeMethods.GetWindowLong(handle, NativeMethods.GwlExStyle);
        NativeMethods.SetWindowLong(handle, NativeMethods.GwlExStyle, style | NativeMethods.WsExToolWindow | NativeMethods.WsExLayered);
        NativeMethods.SetWindowPos(handle, NativeMethods.HwndTopmost, 0, 0, 0, 0, NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate);

        RegisterHotkeys();
        ApplyLockState();
    }

    private void RegisterHotkeys()
    {
        NativeMethods.RegisterHotKey(handle, HotkeyShowHide, NativeMethods.ModNone, (uint)KeyInterop.VirtualKeyFromKey(System.Windows.Input.Key.F8));
        NativeMethods.RegisterHotKey(handle, HotkeyNextRatio, NativeMethods.ModNone, (uint)KeyInterop.VirtualKeyFromKey(System.Windows.Input.Key.F9));
        NativeMethods.RegisterHotKey(handle, HotkeyLock, NativeMethods.ModNone, (uint)KeyInterop.VirtualKeyFromKey(System.Windows.Input.Key.F10));
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == NativeMethods.WmHotkey)
        {
            handled = true;
            switch (wParam.ToInt32())
            {
                case HotkeyShowHide:
                    Visibility = Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
                    break;
                case HotkeyNextRatio:
                    AspectRatioBox.SelectedIndex = (AspectRatioBox.SelectedIndex + 1) % AspectRatio.Presets.Length;
                    break;
                case HotkeyLock:
                    settings.IsLocked = !settings.IsLocked;
                    ApplyLockState();
                    SaveSettings();
                    break;
            }
        }

        return IntPtr.Zero;
    }

    private void ApplySettings()
    {
        settings.AspectRatioIndex = Math.Clamp(AspectRatioBox.SelectedIndex, 0, AspectRatio.Presets.Length - 1);
        settings.GridColor = ColorBox.Text;
        settings.LineThickness = ThicknessSlider.Value;
        settings.LineOpacity = OpacitySlider.Value;

        var brush = new SolidColorBrush(settings.ParsedColor) { Opacity = settings.LineOpacity };
        brush.Freeze();
        GridCanvas.AspectRatio = AspectRatio.Presets[settings.AspectRatioIndex];
        GridCanvas.LineBrush = brush;
        GridCanvas.LineThickness = settings.LineThickness;
        StatusText.Text = $"Grid {AspectRatio.Presets[settings.AspectRatioIndex].Name} • {(settings.IsLocked ? "Locked" : "Unlocked")}";
        SaveSettings();
    }

    private void ApplyLockState()
    {
        ControlPanel.Visibility = settings.IsLocked ? Visibility.Collapsed : Visibility.Visible;
        ResizeMode = settings.IsLocked ? ResizeMode.NoResize : ResizeMode.CanResizeWithGrip;

        if (handle != IntPtr.Zero)
        {
            var style = NativeMethods.GetWindowLong(handle, NativeMethods.GwlExStyle);
            style = settings.IsLocked
                ? style | NativeMethods.WsExTransparent
                : style & ~NativeMethods.WsExTransparent;
            NativeMethods.SetWindowLong(handle, NativeMethods.GwlExStyle, style | NativeMethods.WsExToolWindow | NativeMethods.WsExLayered);
        }

        StatusText.Text = $"Grid {AspectRatio.Presets[settings.AspectRatioIndex].Name} • {(settings.IsLocked ? "Locked" : "Unlocked")}";
    }

    private void AspectRatioBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (initialized) ApplySettings();
    }

    private void ColorBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (initialized) ApplySettings();
    }

    private void ThicknessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (initialized) ApplySettings();
    }

    private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (initialized) ApplySettings();
    }

    private void SaveWindowBounds()
    {
        if (!initialized || WindowState != WindowState.Normal) return;
        settings.Left = Left;
        settings.Top = Top;
        settings.Width = Width;
        settings.Height = Height;
        SaveSettings();
    }

    private void SaveSettings() => settings.Save();

    protected override void OnClosed(EventArgs e)
    {
        if (handle != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(handle, HotkeyShowHide);
            NativeMethods.UnregisterHotKey(handle, HotkeyNextRatio);
            NativeMethods.UnregisterHotKey(handle, HotkeyLock);
        }
        source?.RemoveHook(WndProc);
        base.OnClosed(e);
    }
}
