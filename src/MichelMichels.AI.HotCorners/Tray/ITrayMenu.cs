namespace MichelMichels.AI.HotCorners.Tray;

/// <summary>
/// The menu that opens when the user right-clicks the tray icon.
/// </summary>
public interface ITrayMenu : IDisposable
{
    /// <summary>
    /// Shows the menu at the cursor. The chosen item's click action runs on the UI thread.
    /// </summary>
    void Show(IReadOnlyList<TrayMenuItem> items);
}
