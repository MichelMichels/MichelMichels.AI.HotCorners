namespace MichelMichels.AI.HotCorners.Corners;

/// <summary>
/// Detects when the cursor hits the top-left corner of the primary screen, like the GNOME hot corner.
/// The corner fires once on entry and re-arms only after the cursor has moved away from it.
/// </summary>
public sealed class TopLeftHotCorner
{
    /// <summary>
    /// Size in pixels of the square, inside the screen, that counts as the corner.
    /// </summary>
    private const int HitSize = 2;

    /// <summary>
    /// Distance in pixels the cursor has to move away from the corner before it can fire again.
    /// </summary>
    private const int ReArmDistance = 16;

    private Rectangle primaryBounds;
    private Rectangle[] otherScreenBounds = [];
    private bool isArmed = true;

    public event EventHandler? Triggered;

    public Point CornerPoint => primaryBounds.Location;

    public void UpdateScreens(Rectangle primaryScreenBounds, IEnumerable<Rectangle> otherScreens)
    {
        primaryBounds = primaryScreenBounds;
        otherScreenBounds = otherScreens.ToArray();
        isArmed = true;
    }

    public void HandleMouseMove(Point position, bool isButtonPressed)
    {
        if (IsInCorner(position))
        {
            if (!isArmed)
                return;

            // Entering the corner while dragging (f.e. a window) disarms the corner without firing.
            isArmed = false;
            if (!isButtonPressed)
                Triggered?.Invoke(this, EventArgs.Empty);

            return;
        }

        if (!isArmed && IsAwayFromCorner(position))
            isArmed = true;
    }

    private bool IsInCorner(Point position)
    {
        // Low-level hook coordinates are not clipped yet, so they can be left of or above the screen.
        bool isNearCorner = position.X < primaryBounds.Left + HitSize && position.Y < primaryBounds.Top + HitSize;
        return isNearCorner && !IsOnOtherScreen(position);
    }

    private bool IsAwayFromCorner(Point position)
    {
        return position.X >= primaryBounds.Left + ReArmDistance
            || position.Y >= primaryBounds.Top + ReArmDistance
            || IsOnOtherScreen(position);
    }

    private bool IsOnOtherScreen(Point position)
    {
        foreach (Rectangle bounds in otherScreenBounds)
        {
            if (bounds.Contains(position))
                return true;
        }

        return false;
    }
}
