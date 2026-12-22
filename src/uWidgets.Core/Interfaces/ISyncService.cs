using System;
using uWidgets.Core.Models;
using uWidgets.Core.Models.Settings;

namespace uWidgets.Core.Interfaces;

/// <summary>
/// Result of an attempt to enable synchronization.
/// </summary>
public enum SyncEnableResult
{
    /// <summary>Sync was enabled successfully.</summary>
    Success,

    /// <summary>The requested folder does not exist or the provider is invalid.</summary>
    InvalidPath,

    /// <summary>The data folder already points at the requested location.</summary>
    AlreadyActive
}

/// <summary>
/// Redirects the application data folder to a synced location (e.g. iCloud Drive)
/// so settings and widget data stay in sync across the user's devices.
/// </summary>
public interface ISyncService
{
    /// <summary>Current sync configuration (<see cref="SyncProvider.None"/> when not configured).</summary>
    SyncConfig GetConfig();

    /// <summary>True when a synced data folder is configured.</summary>
    bool IsConfigured { get; }

    /// <summary>True when iCloud Drive appears to be available on this machine.</summary>
    bool IsiCloudAvailable();

    /// <summary>Best-effort path to the local iCloud Drive folder, or <c>null</c> if unknown.</summary>
    string? GetSuggestedPath();

    /// <summary>
    /// Enable synchronization. For <see cref="SyncProvider.iCloud"/>, <paramref name="customPath"/>
    /// overrides the auto-detected folder.
    /// </summary>
    SyncEnableResult Enable(SyncProvider provider, string? customPath = null);

    /// <summary>Disable synchronization and copy the data back to the local folder.</summary>
    bool Disable();

    /// <summary>Write the current in-memory data to disk so the sync client can pick it up.</summary>
    void Flush();

    /// <summary>Raised when the sync configuration changes.</summary>
    event EventHandler? Changed;
}
