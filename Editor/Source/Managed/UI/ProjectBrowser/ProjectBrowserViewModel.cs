// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using System.Linq;
using MortarEngine.Editor.Managed.Core;
using MortarEngine.Editor.Managed.Projects;
using MortarEngine.Editor.Managed.ViewModels;
using ReactiveUI;

namespace MortarEngine.Editor.Managed.UI.ProjectBrowser;

// The recent projects, and what went wrong with the last one that was opened.
public sealed class ProjectBrowserViewModel : ViewModelBase
{
    private string? _problem;

    public ProjectBrowserViewModel(string? problem)
    {
        _problem = problem;
        RecentProjects = EditorPreferences.Load().RecentProjects.Select(path => new RecentProject(path)).ToList();
    }

    public IReadOnlyList<RecentProject> RecentProjects { get; }

    public bool HasRecentProjects => RecentProjects.Count > 0;

    public string? Problem
    {
        get => _problem;
        private set => this.RaiseAndSetIfChanged(ref _problem, value);
    }

    // Replaces the project browser with the editor, unless the project cannot be opened.
    public void Open(string filePath)
    {
        try
        {
            EditorApp.Current.OpenProject(filePath);
        }
        catch (ProjectException error)
        {
            Problem = $"{filePath}\n{error.Message}";
        }
    }
}
