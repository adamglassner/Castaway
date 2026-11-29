using System.IO;
using System.Text.Json;

namespace Castaway.Services;

public static class AppTheme
{
    public const string System = "System";
    public const string Light = "Light";
    public const string Dark = "Dark";
}

/// <summary>Per-user preferences saved to %AppData%\CastHawk\settings.json.</summary>
public sealed class AppSettings
{
    public string Theme { get; set; } = AppTheme.System;

    private static string AppData => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    private static string FilePath => Path.Combine(AppData, "CastHawk", "settings.json");

    public static AppSettings Load()
    {
        MoveOldFolder();
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch
        {
            // Corrupt or unreadable settings fall back to defaults.
        }
        return new AppSettings();
    }

    /// <summary>The app was called Castaway before 0.1.1: move %AppData%\Castaway to %AppData%\CastHawk once.</summary>
    private static void MoveOldFolder()
    {
        try
        {
            string oldFolder = Path.Combine(AppData, "Castaway");
            string newFolder = Path.Combine(AppData, "CastHawk");
            if (Directory.Exists(oldFolder) && !Directory.Exists(newFolder))
                Directory.Move(oldFolder, newFolder);
        }
        catch
        {
            // If the move fails, the app simply starts with default settings.
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // Settings are a convenience; never crash over them.
        }
    }
}
