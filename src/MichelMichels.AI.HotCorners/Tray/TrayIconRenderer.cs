using System.Drawing.Drawing2D;
using MichelMichels.AI.HotCorners.Interop;

namespace MichelMichels.AI.HotCorners.Tray;

/// <summary>
/// Draws the tray icon: a screen outline with a highlighted top-left corner. Gray when the hot corner is paused.
/// </summary>
public static class TrayIconRenderer
{
    private static readonly Color EnabledColor = Color.FromArgb(53, 132, 228);
    private static readonly Color DisabledColor = Color.FromArgb(140, 140, 140);

    public static Icon Create(bool isEnabled, Size size)
    {
        Color color = isEnabled ? EnabledColor : DisabledColor;
        float side = Math.Min(size.Width, size.Height);
        float strokeWidth = Math.Max(1.5f, side / 12f);
        float margin = side * 0.08f + strokeWidth / 2f;
        RectangleF frame = new(margin, margin, side - 2 * margin, side - 2 * margin);
        float cornerRadius = side * 0.18f;
        float hotCornerRadius = frame.Width * 0.55f;

        using Bitmap bitmap = new(size.Width, size.Height);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            using Pen pen = new(color, strokeWidth);
            using SolidBrush brush = new(color);
            graphics.DrawRoundedRectangle(pen, frame, new SizeF(cornerRadius, cornerRadius));

            using GraphicsPath clip = new();
            clip.AddRoundedRectangle(frame, new SizeF(cornerRadius, cornerRadius));
            graphics.SetClip(clip);
            graphics.FillPie(brush, frame.X - hotCornerRadius, frame.Y - hotCornerRadius, 2 * hotCornerRadius, 2 * hotCornerRadius, 0, 90);
        }

        nint iconHandle = bitmap.GetHicon();
        try
        {
            // Clone copies the handle, so the returned icon owns its own handle and can be disposed normally.
            using Icon temporaryIcon = Icon.FromHandle(iconHandle);
            return (Icon)temporaryIcon.Clone();
        }
        finally
        {
            NativeMethods.DestroyIcon(iconHandle);
        }
    }
}
