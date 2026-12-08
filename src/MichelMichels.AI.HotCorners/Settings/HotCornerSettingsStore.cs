using System.IO;
using System.Text.Json;

namespace MichelMichels.AI.HotCorners.Settings;

/// <summary>
/// Reads and writes the settings as JSON in %AppData%\MichelMichels.AI.HotCorners\settings.json.
/// </summary>
public sealed class HotCornerSettingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    private readonly string settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MichelMichels.AI.HotCorners",
        "settings.json");

    public HotCornerSettings Load()
    {
        try
        {
            if (!File.Exists(settingsPath))
                return new HotCornerSettings();

            using FileStream stream = File.OpenRead(settingsPath);
            return JsonSerializer.Deserialize<HotCornerSettings>(stream, SerializerOptions) ?? new HotCornerSettings();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return new HotCornerSettings();
        }
    }

    public void Save(HotCornerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);
        using FileStream stream = File.Create(settingsPath);
        JsonSerializer.Serialize(stream, settings, SerializerOptions);
    }
}
