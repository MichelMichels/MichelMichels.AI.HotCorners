using MichelMichels.AI.HotCorners.Settings;
using MichelMichels.AI.HotCorners.Tray;
using MichelMichels.AI.HotCorners.Updates;
using Velopack;

namespace MichelMichels.AI.HotCorners;

internal static class Program
{
    private const string SingleInstanceMutexName = @"Local\MichelMichels.AI.HotCorners";

    [STAThread]
    private static void Main()
    {
        // Must run first: the installer starts the app with special arguments during install, update and uninstall.
        VelopackApp.Build()
            .OnBeforeUninstallFastCallback(_ => WindowsStartupRegistration.Unregister())
            .Run();

        using Mutex singleInstanceMutex = new(true, SingleInstanceMutexName, out bool isFirstInstance);
        if (!isFirstInstance)
            return;

        GitHubReleaseUpdater updater = new();

        // An update downloaded in an earlier session but never applied (f.e. Windows shut down): install it now.
        // This restarts the app, so the code below does not run.
        updater.ApplyPendingUpdate();

        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApplicationContext(updater));
    }
}
