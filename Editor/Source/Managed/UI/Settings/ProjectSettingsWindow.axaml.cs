// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using MortarEngine.Editor.Managed.Core;

namespace MortarEngine.Editor.Managed.UI.Settings;

public partial class ProjectSettingsWindow : Window
{
    public ProjectSettingsWindow(EditorState state)
    {
        DataContext = new ProjectSettingsViewModel(state);
        InitializeComponent();
    }

    // Closing with the title bar or Alt+F4 does not move the focus, so the text box would keep its change to itself.
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        CommitInterval();
        base.OnClosing(e);
    }

    private void OnIntervalKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            CommitInterval();
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Close();

    private void CommitInterval() =>
        BindingOperations.GetBindingExpressionBase(IntervalBox, TextBox.TextProperty)?.UpdateSource();
}
