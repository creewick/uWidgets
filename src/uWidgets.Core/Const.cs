namespace uWidgets.Core;

/// <summary>
/// Constants for the application.
/// </summary>
public static class Const
{
    /// <summary>
    /// The name of the application.
    /// </summary>
    public const string AppName = "uWidgets";

    /// <summary>
    /// The folder with the application executable.
    /// </summary>
    public static readonly string CurrentFolder = Path.GetDirectoryName(Environment.ProcessPath)!;

    /// <summary>
    /// Local (non-synced) pointer that selects the active data folder. Never synchronized.
    /// </summary>
    public static readonly string ConfigFile = Path.Combine(CurrentFolder, ConfigFileName);

    /// <summary>
    /// The folder with the widget assemblies. Always local — assemblies are not synced.
    /// </summary>
    public static readonly string WidgetsFolder = Path.Combine(CurrentFolder, WidgetsFolderName);

    /// <summary>
    /// The active data folder. Equals <see cref="CurrentFolder"/> unless sync is enabled,
    /// in which case it points to the synced location (e.g. iCloud Drive).
    /// </summary>
    public static string DataFolder => GetDataFolder();

    /// <summary>
    /// The path to the application settings file.
    /// </summary>
    public static string AppSettingsFile => Path.Combine(DataFolder, AppSettingsFileName);

    /// <summary>
    /// The path to the layout file.
    /// </summary>
    public static string LayoutFile => Path.Combine(DataFolder, LayoutFileName);

    internal const string WidgetsFolderName = "Widgets";
    internal const string AppSettingsFileName = "appSettings.json";
    internal const string LayoutFileName = "layout.json";
    internal const string ConfigFileName = "config.json";

    private static string GetDataFolder()
    {
        try
        {
            if (File.Exists(ConfigFile))
            {
                var config = System.Text.Json.JsonSerializer.Deserialize<Models.SyncConfig>(
                    File.ReadAllText(ConfigFile));
                if (config is { Path: not null } && Directory.Exists(config.Path))
                    return config.Path;
            }
        }
        catch
        {
            // Fall back to the local folder if the config is missing or invalid.
        }

        return CurrentFolder;
    }
}
