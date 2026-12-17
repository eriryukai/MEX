// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace MortarEngine.Editor.Managed.UI.NewProject;

public partial class NewProjectWindow : Window
{
    private readonly NewProjectViewModel _viewModel = new();

    public NewProjectWindow()
    {
        DataContext = _viewModel;
        InitializeComponent();
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        NameBox.Focus();
    }

    private async void OnBrowse(object? sender, RoutedEventArgs e)
    {
        IReadOnlyList<IStorageFolder> folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Choose where to create the project",
            AllowMultiple = false
        });

        if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } location)
            _viewModel.Location = location;
    }

    private void OnCreate(object? sender, RoutedEventArgs e) => _viewModel.Create();

    private void OnCancel(object? sender, RoutedEventArgs e) => Close();
}
