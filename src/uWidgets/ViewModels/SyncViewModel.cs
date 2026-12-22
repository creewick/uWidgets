using System;
using ReactiveUI;
using uWidgets.Core.Interfaces;
using uWidgets.Core.Models.Settings;

namespace uWidgets.ViewModels;

/// <summary>
/// View model for the Sync settings page.
/// </summary>
public class SyncViewModel : ReactiveObject
{
    private readonly ISyncService syncService;

    private bool isEnabled;
    private int selectedProviderIndex;
    private string syncPath = "";

    public SyncViewModel(ISyncService syncService, IAppSettingsProvider appSettingsProvider)
    {
        this.syncService = syncService;
        _ = appSettingsProvider;

        syncService.Changed += (_, _) => RefreshFromService();

        var config = syncService.GetConfig();
        isEnabled = config.Provider != SyncProvider.None;
        selectedProviderIndex = config.Provider == SyncProvider.Folder ? 1 : 0;
        syncPath = config.Path ?? syncService.GetSuggestedPath() ?? "";
    }

    /// <summary>Whether synchronization is currently enabled.</summary>
    public bool IsEnabled
    {
        get => isEnabled;
        set
        {
            if (value == isEnabled) return;

            bool ok;
            if (value)
            {
                var provider = selectedProviderIndex == 1 ? SyncProvider.Folder : SyncProvider.iCloud;
                var path = string.IsNullOrWhiteSpace(syncPath) ? null : syncPath;
                ok = syncService.Enable(provider, path) is SyncEnableResult.Success or SyncEnableResult.AlreadyActive;
            }
            else
            {
                ok = syncService.Disable();
            }

            if (!ok)
            {
                // Revert the toggle so the UI matches the actual (unchanged) state.
                this.RaisePropertyChanged(nameof(IsEnabled));
                return;
            }

            this.RaiseAndSetIfChanged(ref isEnabled, value);
            OnConfigurationChanged();
        }
    }

    /// <summary>Index of the selected provider (0 = iCloud Drive, 1 = Custom folder).</summary>
    public int SelectedProviderIndex
    {
        get => selectedProviderIndex;
        set => this.RaiseAndSetIfChanged(ref selectedProviderIndex, value);
    }

    /// <summary>Path to the synced folder.</summary>
    public string SyncPath
    {
        get => syncPath;
        set => this.RaiseAndSetIfChanged(ref syncPath, value);
    }

    /// <summary>True when iCloud Drive appears to be available on this machine.</summary>
    public bool IsiCloudAvailable => syncService.IsiCloudAvailable();

    private void RefreshFromService()
    {
        var config = syncService.GetConfig();
        this.RaiseAndSetIfChanged(ref isEnabled, config.Provider != SyncProvider.None);
        this.RaiseAndSetIfChanged(ref syncPath, config.Path ?? syncService.GetSuggestedPath() ?? "");
        this.RaisePropertyChanged(nameof(IsiCloudAvailable));
    }

    /// <summary>Write the current data to disk so the sync client can pick it up.</summary>
    public void SyncNow() => syncService.Flush();

    /// <summary>
    /// Raised after the sync configuration changes, so the host can restart the
    /// application and apply the new data folder.
    /// </summary>
    public event Action? RequestRestart;

    private void OnConfigurationChanged()
    {
        RefreshFromService();
        RequestRestart?.Invoke();
    }
}
