using System;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;
using uWidgets.Core.Interfaces;
using uWidgets.Core.Models;
using uWidgets.Core.Models.Settings;

namespace uWidgets.Core.Services;

/// <inheritdoc cref="ISyncService"/>
public class SyncService : ISyncService
{
    private readonly IAppSettingsProvider appSettingsProvider;
    private readonly ILayoutProvider layoutProvider;

    /// <inheritdoc />
    public SyncService(IAppSettingsProvider appSettingsProvider, ILayoutProvider layoutProvider)
    {
        this.appSettingsProvider = appSettingsProvider;
        this.layoutProvider = layoutProvider;
    }

    /// <inheritdoc />
    public event EventHandler? Changed;

    /// <inheritdoc />
    public SyncConfig GetConfig()
    {
        try
        {
            if (File.Exists(Const.ConfigFile))
            {
                var config = JsonSerializer.Deserialize<SyncConfig>(File.ReadAllText(Const.ConfigFile));
                if (config is { Path: not null } && Directory.Exists(config.Path))
                    return config;
            }
        }
        catch
        {
            // Ignore malformed config and report as not configured.
        }

        return new SyncConfig(SyncProvider.None, null);
    }

    /// <inheritdoc />
    public bool IsConfigured => GetConfig().Provider != SyncProvider.None;

    /// <inheritdoc />
    public bool IsiCloudAvailable()
    {
        var path = GetSuggestedPath();
        return path != null && Directory.Exists(path);
    }

    /// <inheritdoc />
    public string? GetSuggestedPath()
    {
        if (OperatingSystem.IsWindows())
        {
            var registryPath = ReadICloudRegistryPath();
            if (!string.IsNullOrWhiteSpace(registryPath) && Directory.Exists(registryPath))
                return registryPath;

            var defaultPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "iCloudDrive");
            if (Directory.Exists(defaultPath))
                return defaultPath;
        }
        else if (OperatingSystem.IsMacOS())
        {
            var macPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Library", "Mobile Documents", "com~apple~CloudDocs");
            if (Directory.Exists(macPath))
                return macPath;
        }

        return null;
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static string? ReadICloudRegistryPath()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Apple Inc.\iCloud");
            if (key == null) return null;

            return key.GetValue("DrivePath") as string
                   ?? key.GetValue("iCloudDrive") as string
                   ?? key.GetValue("Path") as string;
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public SyncEnableResult Enable(SyncProvider provider, string? customPath = null)
    {
        if (provider == SyncProvider.None)
            return SyncEnableResult.InvalidPath;

        var target = provider switch
        {
            SyncProvider.iCloud => customPath ?? GetSuggestedPath(),
            SyncProvider.Folder => customPath,
            _ => null
        };

        if (string.IsNullOrWhiteSpace(target) || !Directory.Exists(target))
            return SyncEnableResult.InvalidPath;

        var dataFolder = Path.Combine(target, Const.AppName);
        Directory.CreateDirectory(dataFolder);

        var current = Const.DataFolder;
        if (string.Equals(
                Path.GetFullPath(dataFolder).TrimEnd('\\', '/'),
                Path.GetFullPath(current).TrimEnd('\\', '/'),
                StringComparison.OrdinalIgnoreCase))
            return SyncEnableResult.AlreadyActive;

        // Copy the current data into the synced folder. Don't overwrite files that
        // already exist there (e.g. data already downloaded from another device).
        foreach (var fileName in new[] { Const.AppSettingsFileName, Const.LayoutFileName })
        {
            var source = Path.Combine(current, fileName);
            var destination = Path.Combine(dataFolder, fileName);
            if (!File.Exists(destination) && File.Exists(source))
                File.Copy(source, destination);
        }

        var config = new SyncConfig(provider, dataFolder);
        File.WriteAllText(Const.ConfigFile,
            JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));

        Changed?.Invoke(this, EventArgs.Empty);
        return SyncEnableResult.Success;
    }

    /// <inheritdoc />
    public bool Disable()
    {
        var config = GetConfig();
        if (config.Provider == SyncProvider.None || config.Path == null)
            return true;

        var current = Const.DataFolder;
        foreach (var fileName in new[] { Const.AppSettingsFileName, Const.LayoutFileName })
        {
            var source = Path.Combine(config.Path, fileName);
            if (File.Exists(source))
                File.Copy(source, Path.Combine(current, fileName), true);
        }

        if (File.Exists(Const.ConfigFile))
            File.Delete(Const.ConfigFile);

        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <inheritdoc />
    public void Flush()
    {
        try
        {
            appSettingsProvider.Flush();
            layoutProvider.Flush();
        }
        catch
        {
            // Best-effort; ignore write errors during flush.
        }
    }
}
