// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.IO;
using MortarEngine.Editor.Managed.Core;
using MortarEngine.Editor.Managed.Projects;
using MortarEngine.Editor.Managed.ViewModels;
using ReactiveUI;

namespace MortarEngine.Editor.Managed.UI.NewProject;

// The name and place of a new project, checked while they are typed.
public sealed class NewProjectViewModel : ViewModelBase
{
    private string _name = string.Empty;
    private string _location = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mortar Projects");
    private string? _failure;

    public string Name
    {
        get => _name;
        set
        {
            this.RaiseAndSetIfChanged(ref _name, value ?? string.Empty);
            OnInputChanged();
        }
    }

    public string Location
    {
        get => _location;
        set
        {
            this.RaiseAndSetIfChanged(ref _location, value ?? string.Empty);
            OnInputChanged();
        }
    }

    public string[] Templates { get; } = ["Blank"];

    public bool CanCreate => NewProjectRules.GetProblem(_name.Trim(), _location.Trim()) == null;

    // Where the project will go, or why it cannot be created.
    public string Message => _failure
        ?? NewProjectRules.GetProblem(_name.Trim(), _location.Trim())
        ?? Path.Combine(_location.Trim(), _name.Trim(), _name.Trim() + ProjectSystem.FileExtension);

    public bool HasFailed => _failure != null;

    // Creates the project and replaces the project browser with the editor.
    public void Create()
    {
        try
        {
            EditorApp.Current.CreateProject(_location.Trim(), _name.Trim());
        }
        catch (ProjectException error)
        {
            _failure = error.Message;
            RaiseMessageChanged();
        }
    }

    private void OnInputChanged()
    {
        _failure = null;
        RaiseMessageChanged();
    }

    private void RaiseMessageChanged()
    {
        this.RaisePropertyChanged(nameof(CanCreate));
        this.RaisePropertyChanged(nameof(Message));
        this.RaisePropertyChanged(nameof(HasFailed));
    }
}
