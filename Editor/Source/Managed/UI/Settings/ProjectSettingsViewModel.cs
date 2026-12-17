// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Globalization;
using MortarEngine.Editor.Managed.Core;
using MortarEngine.Editor.Managed.Projects;
using MortarEngine.Editor.Managed.ViewModels;
using ReactiveUI;

namespace MortarEngine.Editor.Managed.UI.Settings;

// The settings of the open project. A change is written to the project file at once.
public sealed class ProjectSettingsViewModel : ViewModelBase
{
    private readonly EditorState _state;
    private string? _problem;

    public ProjectSettingsViewModel(EditorState state)
    {
        _state = state;
    }

    public ProjectInfo Project => _state.Project;

    public bool AutoSave
    {
        get => Project.AutoSave;
        set
        {
            if (value != Project.AutoSave)
                Save(value, Project.AutoSaveIntervalSeconds);
        }
    }

    public string AutoSaveInterval
    {
        get => Project.AutoSaveIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        set
        {
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int seconds)
                || seconds < ProjectSystem.MinAutoSaveIntervalSeconds
                || seconds > ProjectSystem.MaxAutoSaveIntervalSeconds)
            {
                Problem = $"The interval is a number of seconds from {ProjectSystem.MinAutoSaveIntervalSeconds} to {ProjectSystem.MaxAutoSaveIntervalSeconds}.";
                return;
            }

            Problem = null;
            if (seconds != Project.AutoSaveIntervalSeconds)
                Save(Project.AutoSave, seconds);
        }
    }

    public string? Problem
    {
        get => _problem;
        private set => this.RaiseAndSetIfChanged(ref _problem, value);
    }

    private void Save(bool autoSave, int autoSaveIntervalSeconds)
    {
        try
        {
            _state.Project = ProjectSystem.SaveSettings(autoSave, autoSaveIntervalSeconds);
            Problem = null;
        }
        catch (ProjectException error)
        {
            Problem = error.Message;
        }

        this.RaisePropertyChanged(nameof(Project));
        this.RaisePropertyChanged(nameof(AutoSave));
        this.RaisePropertyChanged(nameof(AutoSaveInterval));
    }
}
