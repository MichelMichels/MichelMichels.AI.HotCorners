using Velopack;
using Velopack.Sources;

namespace MichelMichels.AI.HotCorners.Updates;

/// <summary>
/// Updates the installed app from the releases of the GitHub repository. Does nothing when the app is not
/// installed (f.e. when it runs from the build output).
/// </summary>
public sealed class GitHubReleaseUpdater
{
    private const string RepositoryUrl = "https://github.com/MichelMichels/MichelMichels.AI.HotCorners";

    private readonly UpdateManager updateManager = new(new GithubSource(RepositoryUrl, null, false));
    private UpdateInfo? downloadedUpdate;

    public bool IsInstalled => updateManager.IsInstalled;

    /// <summary>
    /// Version of the running app, or null when it is not installed.
    /// </summary>
    public string? CurrentVersion => updateManager.CurrentVersion?.ToString();

    /// <summary>
    /// Version of the update that is downloaded and waits to be installed, or null when there is none.
    /// </summary>
    public string? DownloadedVersion => downloadedUpdate?.TargetFullRelease.Version.ToString();

    /// <summary>
    /// Checks GitHub for a newer release and downloads it.
    /// </summary>
    /// <returns>The downloaded version, or null when the app is up to date.</returns>
    public async Task<string?> DownloadLatestRelease(CancellationToken cancellationToken)
    {
        if (!IsInstalled)
            return null;

        UpdateInfo? update = await updateManager.CheckForUpdatesAsync();
        if (update is null)
            return null;

        await updateManager.DownloadUpdatesAsync(update, null, cancellationToken);
        downloadedUpdate = update;
        return DownloadedVersion;
    }

    /// <summary>
    /// Installs the downloaded update and restarts the app. Exits the process.
    /// </summary>
    public void RestartAndApplyUpdate()
    {
        if (downloadedUpdate is not null)
            updateManager.ApplyUpdatesAndRestart(downloadedUpdate.TargetFullRelease);
    }

    /// <summary>
    /// Installs the downloaded update silently once the app has exited, without restarting it.
    /// </summary>
    public void ApplyUpdateAfterExit()
    {
        if (downloadedUpdate is not null)
            updateManager.WaitExitThenApplyUpdates(downloadedUpdate.TargetFullRelease, silent: true, restart: false);
    }

    /// <summary>
    /// Installs an update that was downloaded earlier but never installed, and restarts the app.
    /// </summary>
    public void ApplyPendingUpdate()
    {
        if (IsInstalled && updateManager.UpdatePendingRestart is VelopackAsset pendingUpdate)
            updateManager.ApplyUpdatesAndRestart(pendingUpdate);
    }
}
