namespace TapItUp.Game;

/// <summary>
/// Draws a dark track with a rainbow fill whose width matches the current health.
/// </summary>
public sealed class HealthBarDrawable : IDrawable
{
    private static readonly Color TrackColor = Color.FromArgb("#1A1A2E");
    private static readonly Color MarkerColor = Colors.White;

    private static readonly LinearGradientPaint RainbowPaint = new()
    {
        StartPoint = new Point(0, 0),
        EndPoint = new Point(1, 0),
        GradientStops =
        [
            new PaintGradientStop(0.00f, Color.FromArgb("#FF2D2D")),
            new PaintGradientStop(0.17f, Color.FromArgb("#FF8C00")),
            new PaintGradientStop(0.34f, Color.FromArgb("#FFE45E")),
            new PaintGradientStop(0.50f, Color.FromArgb("#00FF88")),
            new PaintGradientStop(0.67f, Color.FromArgb("#00C2FF")),
            new PaintGradientStop(0.83f, Color.FromArgb("#4169E1")),
            new PaintGradientStop(1.00f, Color.FromArgb("#9B30FF")),
        ]
    };

    /// <summary>Current health from 0 (empty) to 1 (full).</summary>
    public double Health { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var width = dirtyRect.Width;
        var height = dirtyRect.Height;
        if (width <= 0f || height <= 0f) return;

        var radius = height / 2f;

        canvas.FillColor = TrackColor;
        canvas.FillRoundedRectangle(0f, 0f, width, height, radius);

        var fillWidth = width * (float)Math.Clamp(Health, 0d, 1d);
        if (fillWidth <= 0f) return;

        canvas.SaveState();
        canvas.ClipRectangle(0f, 0f, fillWidth, height);
        canvas.SetFillPaint(RainbowPaint, new RectF(0f, 0f, width, height));
        canvas.FillRoundedRectangle(0f, 0f, width, height, radius);
        canvas.RestoreState();

        // Bright edge marks the exact health level
        if (fillWidth > radius && fillWidth < width - radius)
        {
            canvas.FillColor = MarkerColor;
            canvas.FillRectangle(fillWidth - 2f, 0f, 2f, height);
        }
    }
}
