using MichelMichels.HotCorners.Tray;

namespace MichelMichels.HotCorners;

internal static class Program
{
    private const string SingleInstanceMutexName = @"Local\MichelMichels.HotCorners";

    [STAThread]
    private static void Main()
    {
        using Mutex singleInstanceMutex = new(true, SingleInstanceMutexName, out bool isFirstInstance);
        if (!isFirstInstance)
            return;

        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApplicationContext());
    }
}
