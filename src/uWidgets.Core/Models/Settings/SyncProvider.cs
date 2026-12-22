namespace uWidgets.Core.Models.Settings;

/// <summary>
/// Where the application data is synchronized.
/// </summary>
public enum SyncProvider
{
    /// <summary>No synchronization.</summary>
    None = 0,

    /// <summary>Apple iCloud Drive (via iCloud for Windows or macOS).</summary>
    iCloud = 1,

    /// <summary>Any custom folder, e.g. OneDrive, Dropbox or a network share.</summary>
    Folder = 2
}
