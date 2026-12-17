// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Interactivity;
using MortarEngine.Editor.Managed.Core;
using MortarEngine.Editor.Managed.UI.Settings;
using MortarEngine.Editor.Managed.UI.TitleBar;

namespace MortarEngine.Editor.Managed.UI.MenuBar;

public partial class MainMenu : UserControl
{
    public MainMenu()
    {
        InitializeComponent();
    }

    private Window? Owner => TopLevel.GetTopLevel(this) as Window;

    private void OnProjectSettings(object? sender, RoutedEventArgs e)
    {
        if (Owner is { } owner && DataContext is TitleBarViewModel viewModel)
            new ProjectSettingsWindow(viewModel.State).ShowDialog(owner);
    }

    private void OnEditorSettings(object? sender, RoutedEventArgs e)
    {
        if (Owner is { } owner)
            new EditorSettingsWindow().ShowDialog(owner);
    }

    private void OnSwitchProject(object? sender, RoutedEventArgs e) => EditorApp.Current.SwitchProject();

    private void OnExit(object? sender, RoutedEventArgs e) => Owner?.Close();
}
