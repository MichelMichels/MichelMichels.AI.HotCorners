namespace MichelMichels.AI.HotCorners.Input;

public sealed class MouseMovedEventArgs(Point position, bool isButtonPressed) : EventArgs
{
    /// <summary>
    /// Cursor position in physical screen coordinates.
    /// </summary>
    public Point Position { get; } = position;

    /// <summary>
    /// True while a mouse button is held down, f.e. while dragging a window.
    /// </summary>
    public bool IsButtonPressed { get; } = isButtonPressed;
}
