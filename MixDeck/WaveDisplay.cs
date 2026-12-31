using static MixDeck.L;
using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace MixDeck;

public sealed class WaveDisplay : FrameworkElement
{
    private static readonly Pen Played = Stroke(0x59, 0xE3, 0xB0, 3);
    private static readonly Pen Remaining = Stroke(0x60, 0x6B, 0x80, 3);
    private static readonly Pen Empty = Stroke(0x4D, 0x57, 0x6A, 2);
    private static readonly Pen Head = Stroke(0xFF, 0xFF, 0xFF, 2);
    private static readonly Pen Hover = Stroke(0xBE, 0xF9, 0xE4, 1);
    private static readonly Pen FocusRing = Stroke(0x59, 0xE3, 0xB0, 1);

    private StreamGeometry? wave;
    private Size waveSize;
    private double? preview;
    private double drawn = double.NaN;
    private ToolTip? hint;

    public event Action<double>? SeekRequested;

    public static readonly DependencyProperty PeaksProperty =
        DependencyProperty.Register(nameof(Peaks), typeof(float[]), typeof(WaveDisplay),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender,
                (d, _) => ((WaveDisplay)d).wave = null));

    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(nameof(Progress), typeof(double), typeof(WaveDisplay),
            new FrameworkPropertyMetadata(0d, (d, e) =>
            {
                var view = (WaveDisplay)d;
                var p = (double)e.NewValue;
                if (!view.IsMouseCaptured && (p == 0 || p == 1 || double.IsNaN(view.drawn) ||
                    Math.Abs(p - view.drawn) * view.ActualWidth >= .25))
                    view.InvalidateVisual();
            }, (_, value) => Unit((double)value)));

    public static readonly DependencyProperty DurationProperty =
        DependencyProperty.Register(nameof(Duration), typeof(double), typeof(WaveDisplay),
            new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender, (d, e) =>
            {
                var view = (WaveDisplay)d;
                bool enabled = (double)e.NewValue > 0;
                view.Focusable = enabled;
                view.Cursor = enabled ? Cursors.Hand : Cursors.Arrow;
                if (!enabled) view.CancelPreview();
            }, (_, value) => (double)value is > 0 and < double.PositiveInfinity ? value : 0d));

    public float[]? Peaks { get => (float[]?)GetValue(PeaksProperty); set => SetValue(PeaksProperty, value); }
    public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
    public double Duration { get => (double)GetValue(DurationProperty); set => SetValue(DurationProperty, value); }

    public WaveDisplay()
    {
        AutomationProperties.SetName(this, T("Position"));
        IsKeyboardFocusedChanged += (_, _) => InvalidateVisual();
        Unloaded += (_, _) => CancelPreview();
        IsEnabledChanged += (_, _) => { if (!IsEnabled) CancelPreview(); };
    }

    private static double Unit(double p) => double.IsFinite(p) ? Math.Clamp(p, 0, 1) : 0;

    private static Pen Stroke(byte r, byte g, byte b, double size)
    {
        var pen = new Pen(new SolidColorBrush(Color.FromRgb(r, g, b)), size)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
        };
        pen.Freeze();
        return pen;
    }

    protected override Size MeasureOverride(Size availableSize) =>
        new(Math.Min(250, availableSize.Width), Math.Min(52, availableSize.Height));

    private StreamGeometry BuildWave(Size size)
    {
        var peaks = Peaks;
        var geometry = new StreamGeometry();
        int bars = Math.Max(1, (int)(size.Width / 5));
        double center = size.Height * .5;
        using (var ctx = geometry.Open())
        {
            for (int i = 0; i < bars; i++)
            {
                double x = size.Width * (i + .5) / bars;
                double half = .05;
                if (peaks is { Length: > 0 })
                {
                    int start = (int)((long)i * peaks.Length / bars);
                    int end = Math.Max(start + 1, (int)((long)(i + 1) * peaks.Length / bars));
                    double peak = 0, sum = 0;
                    for (int j = start; j < end; j++)
                    {
                        double value = Unit(peaks[j]);
                        peak = Math.Max(peak, value);
                        sum += value;
                    }
                    double level = .65 * peak + .35 * sum / (end - start);
                    half = Math.Max(.05, level * (center - 5));
                }
                ctx.BeginFigure(new Point(x, center - half), false, false);
                ctx.LineTo(new Point(x, center + half), true, false);
            }
        }
        geometry.Freeze();
        return geometry;
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
        if (w < 4 || h < 6) return;

        // Keep the expensive shape frozen. Playback only changes the clipping rectangle.
        if (wave == null || waveSize != RenderSize)
        {
            waveSize = RenderSize;
            wave = BuildWave(waveSize);
        }
        bool hasData = Peaks is { Length: > 0 };
        dc.DrawGeometry(null, hasData ? Remaining : Empty, wave);
        if (!hasData && Duration == 0) return;

        drawn = IsMouseCaptured && preview.HasValue ? preview.Value : Progress;
        double head = Math.Clamp(drawn * w, 1, w - 1);
        if (drawn > 0 && hasData)
        {
            dc.PushClip(new RectangleGeometry(new Rect(0, 0, drawn * w, h)));
            dc.DrawGeometry(null, Played, wave);
            dc.Pop();
        }
        if (!IsMouseCaptured && preview is double hover)
        {
            double x = Math.Clamp(hover * w, 1, w - 1);
            dc.DrawLine(Hover, new Point(x, 3), new Point(x, h - 3));
        }
        dc.DrawLine(Head, new Point(head, 2), new Point(head, h - 2));
        if (IsKeyboardFocused && !IsMouseOver && !IsMouseCaptured)
            dc.DrawRoundedRectangle(null, FocusRing, new Rect(.5, .5, w - 1, h - 1), 4, 4);
    }

    private void PreviewAt(double x)
    {
        if (Duration <= 0 || ActualWidth <= 0 || !IsEnabled) return;
        preview = Unit(x / ActualWidth);
        long seconds = (long)Math.Min(TimeSpan.MaxValue.TotalSeconds, Duration * preview.Value);
        string time = seconds >= 3600
            ? $"{seconds / 3600}:{seconds / 60 % 60:00}:{seconds % 60:00}"
            : $"{seconds / 60}:{seconds % 60:00}";
        hint ??= new ToolTip
        {
            Placement = PlacementMode.Relative,
            PlacementTarget = this,
            VerticalOffset = -30,
            Background = new SolidColorBrush(Color.FromRgb(0x2A, 0x32, 0x41)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(8, 4, 8, 4),
            FontSize = 12,
            IsHitTestVisible = false,
            StaysOpen = true
        };
        hint.Content = time;
        hint.HorizontalOffset = Math.Clamp(x - time.Length * 3.5 - 8, 0, Math.Max(0, ActualWidth - time.Length * 7 - 16));
        hint.IsOpen = true;
        InvalidateVisual();
    }

    private void CancelPreview()
    {
        if (IsMouseCaptured) ReleaseMouseCapture();
        if (hint != null) hint.IsOpen = false;
        preview = null;
        InvalidateVisual();
    }

    private void Request(double target)
    {
        target = Unit(target);
        SetCurrentValue(ProgressProperty, target);
        SeekRequested?.Invoke(target);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        PreviewAt(e.GetPosition(this).X);
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        if (!IsMouseCaptured) CancelPreview();
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (Duration <= 0) return;
        Focus();
        if (CaptureMouse()) PreviewAt(e.GetPosition(this).X);
        e.Handled = true;
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (!IsMouseCaptured) return;
        double target = Unit(e.GetPosition(this).X / ActualWidth);
        ReleaseMouseCapture();
        if (Duration > 0) Request(target);
        e.Handled = true;
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        if (!IsMouseCaptured) CancelPreview();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (Duration <= 0) return;
        double step = (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? 1 : 5) / Duration;
        switch (e.Key)
        {
            case Key.Left: Request(Progress - step); break;
            case Key.Right: Request(Progress + step); break;
            case Key.Home: Request(0); break;
            case Key.End: Request(1); break;
            case Key.Escape when IsMouseCaptured: CancelPreview(); break;
            default: return;
        }
        e.Handled = true;
    }
}
