// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using MortarEngine.Editor.Managed.Scene;
using MortarEngine.Editor.Managed.UI.ActorAssets;

namespace MortarEngine.Editor.Managed.UI.ContentBrowser;

public partial class ContentBrowserPanel : UserControl
{
    public ContentBrowserPanel()
    {
        InitializeComponent();
    }

    private void OnCreateActorAsset(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is Window owner)
            new ActorClassBrowserWindow().ShowDialog(owner);
    }

    private void OnAssetDoubleTapped(object? sender, TappedEventArgs e) => OpenActorEditor();

    private void OnOpenActorEditor(object? sender, RoutedEventArgs e) => OpenActorEditor();

    private void OpenActorEditor()
    {
        if (TopLevel.GetTopLevel(this) is Window owner && Assets.SelectedItem is ContentItem { IsActorAsset: true } asset)
            new ActorAssetEditorWindow(asset).ShowDialog(owner);
    }
}
