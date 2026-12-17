// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MortarEngine.Editor.Managed.Projects;
using MortarEngine.Editor.Managed.Styling;
using MortarEngine.Editor.Managed.UI.NewProject;

namespace MortarEngine.Editor.Managed.UI.ProjectBrowser;

// The window shown when no project is open. Choosing one replaces it with the editor.
public partial class ProjectBrowserWindow : Window
{
    private readonly ProjectBrowserViewModel _viewModel;

    public ProjectBrowserWindow()
        : this(null)
    {
    }

    // problem: why the project on the command line could not be opened.
    public ProjectBrowserWindow(string? problem)
    {
        _viewModel = new ProjectBrowserViewModel(problem);
        DataContext = _viewModel;
        InitializeComponent();
        Icon = EditorWindowIcon.Load();
    }

    private void OnOpenRecent(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: RecentProject project })
            _viewModel.Open(project.FilePath);
    }

    private void OnNewProject(object? sender, RoutedEventArgs e) => new NewProjectWindow().ShowDialog(this);

    private async void OnOpenProject(object? sender, RoutedEventArgs e)
    {
        IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Project",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Mortar Project") { Patterns = ["*" + ProjectSystem.FileExtension] }
            ]
        });

        if (files.Count > 0 && files[0].TryGetLocalPath() is { } filePath)
            _viewModel.Open(filePath);
    }
}
