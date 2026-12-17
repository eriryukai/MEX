// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MortarEngine.Editor.Managed.UI.ActorAssets;

public partial class ActorClassBrowserWindow : Window
{
    public ActorClassBrowserWindow()
    {
        InitializeComponent();
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
