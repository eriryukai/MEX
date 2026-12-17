// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Collections.ObjectModel;
using MortarEngine.Editor.Managed.Projects;
using MortarEngine.Editor.Managed.ViewModels;
using ReactiveUI;

namespace MortarEngine.Editor.Managed.Core;

// Shared, observable state for the whole editor. Regions bind to this instead of
// reaching into each other, mirroring how the engine hands subsystem state around
// through Application rather than through the layers themselves.
public sealed class EditorState : ViewModelBase
{
    private bool _isPlaying;
    private ProjectInfo _project;

    public EditorState(ProjectInfo project, bool showSampleScene)
    {
        _project = project;
        ShowSampleScene = showSampleScene;
    }

    public ProjectInfo Project
    {
        get => _project;
        set => this.RaiseAndSetIfChanged(ref _project, value);
    }

    // Fills the panels with made-up content, to look at their layout and styling. Nothing in it reaches the engine.
    public bool ShowSampleScene { get; }

    public bool IsPlaying
    {
        get => _isPlaying;
        set => this.RaiseAndSetIfChanged(ref _isPlaying, value);
    }

    // Status messages land here newest-first and render in the title-bar notifications bell.
    public ObservableCollection<string> Notifications { get; } = new();

    public void ReportStatus(string status) =>
        Notifications.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {status}");
}
