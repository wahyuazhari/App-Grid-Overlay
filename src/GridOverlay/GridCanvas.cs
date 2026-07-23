using System.Windows;
using System.Windows.Media;

namespace GridOverlay;

public sealed class GridCanvas : FrameworkElement
{
    public static readonly DependencyProperty AspectRatioProperty = DependencyProperty.Register(
        nameof(AspectRatio), typeof(AspectRatio), typeof(GridCanvas), new FrameworkPropertyMetadata(AspectRatio.Presets[0], FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty LineBrushProperty = DependencyProperty.Register(
        nameof(LineBrush), typeof(Brush), typeof(GridCanvas), new FrameworkPropertyMetadata(Brushes.Lime, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty LineThicknessProperty = DependencyProperty.Register(
        nameof(LineThickness), typeof(double), typeof(GridCanvas), new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));

    public AspectRatio AspectRatio
    {
        get => (AspectRatio)GetValue(AspectRatioProperty);
        set => SetValue(AspectRatioProperty, value);
    }

    public Brush LineBrush
    {
        get => (Brush)GetValue(LineBrushProperty);
        set => SetValue(LineBrushProperty, value);
    }

    public double LineThickness
    {
        get => (double)GetValue(LineThicknessProperty);
        set => SetValue(LineThicknessProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var bounds = GetCenteredBounds(RenderSize, AspectRatio.Value);
        var pen = new Pen(LineBrush, LineThickness);
        pen.Freeze();

        dc.DrawRectangle(null, pen, bounds);

        var thirdWidth = bounds.Width / 3.0;
        var thirdHeight = bounds.Height / 3.0;

        for (var i = 1; i <= 2; i++)
        {
            var x = bounds.Left + thirdWidth * i;
            var y = bounds.Top + thirdHeight * i;
            dc.DrawLine(pen, new Point(x, bounds.Top), new Point(x, bounds.Bottom));
            dc.DrawLine(pen, new Point(bounds.Left, y), new Point(bounds.Right, y));
        }
    }

    private static Rect GetCenteredBounds(Size available, double aspectRatio)
    {
        var width = available.Width;
        var height = width / aspectRatio;

        if (height > available.Height)
        {
            height = available.Height;
            width = height * aspectRatio;
        }

        return new Rect((available.Width - width) / 2.0, (available.Height - height) / 2.0, width, height);
    }
}
