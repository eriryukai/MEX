// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Dock.Model.Mvvm.Controls;
using MortarEngine.Editor.Managed.UI.SceneHierarchy;

namespace MortarEngine.Editor.Managed.UI.Details;

// The fields of the actor that is selected in the hierarchy.
public sealed class DetailsViewModel : Tool
{
    public DetailsViewModel(SceneHierarchyViewModel hierarchy)
    {
        Hierarchy = hierarchy;
    }

    public SceneHierarchyViewModel Hierarchy { get; }
}
