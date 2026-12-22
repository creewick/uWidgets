using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using uWidgets.Core.Interfaces;
using uWidgets.ViewModels;

namespace uWidgets.Views.Pages;

public partial class Sync : UserControl
{
    public Sync(IAppSettingsProvider appSettingsProvider, ISyncService syncService)
    {
        DataContext = new SyncViewModel(syncService, appSettingsProvider);
        if (DataContext is SyncViewModel vm)
            vm.RequestRestart += OnRequestRestart;
        InitializeComponent();
    }

    private void OnRequestRestart()
    {
        if (TopLevel.GetTopLevel(this) is Settings settings)
            settings.RestartApplication();
    }

    private async void Browse_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel is null) return;

        var result = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select iCloud Drive folder",
            AllowMultiple = false
        });

        if (result.Count > 0 && DataContext is SyncViewModel vm)
            vm.SyncPath = result[0].Path.LocalPath;
    }

    private void SyncNow_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SyncViewModel vm)
            vm.SyncNow();
    }
}
