// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MortarEngine.Editor.Managed.UI.Settings;

public partial class EditorSettingsWindow : Window
{
    public EditorSettingsWindow()
    {
        InitializeComponent();
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
