// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using System.Linq;
using Dock.Model.Mvvm.Controls;
using MortarEngine.Editor.Managed.Scene;

namespace MortarEngine.Editor.Managed.UI.SceneHierarchy;

// The actors of the open scene. Details shows the selected one.
public sealed class SceneHierarchyViewModel : Tool
{
    private SceneActor? _selectedActor;

    public SceneHierarchyViewModel(IReadOnlyList<SceneActor> actors)
    {
        Actors = actors;
        _selectedActor = actors.Count > 0 ? actors[0] : null;
    }

    public IReadOnlyList<SceneActor> Actors { get; }

    public bool HasActors => Actors.Count > 0;

    public string CountText => $"{Actors.Sum(actor => actor.Count)} actors";

    public SceneActor? SelectedActor
    {
        get => _selectedActor;
        set => SetProperty(ref _selectedActor, value);
    }
}
