using uWidgets.Core.Models.Settings;

namespace uWidgets.Core.Models;

/// <summary>
/// Local, non-synced pointer that selects the active data folder.
/// Stored next to the executable as <c>config.json</c> and never synchronized,
/// so each device can decide where its data lives.
/// </summary>
/// <param name="Provider">The sync provider that owns the folder.</param>
/// <param name="Path">Absolute path to the synced data folder (null when not configured).</param>
public record SyncConfig(SyncProvider Provider, string? Path);
