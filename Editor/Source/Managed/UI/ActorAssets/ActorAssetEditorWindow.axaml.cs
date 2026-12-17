// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Interactivity;
using MortarEngine.Editor.Managed.Scene;

namespace MortarEngine.Editor.Managed.UI.ActorAssets;

public partial class ActorAssetEditorWindow : Window
{
    public ActorAssetEditorWindow(ContentItem asset)
    {
        DataContext = new ActorAssetEditorViewModel(asset);
        InitializeComponent();
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
