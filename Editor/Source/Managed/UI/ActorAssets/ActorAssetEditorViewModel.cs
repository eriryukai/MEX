// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Linq;
using MortarEngine.Editor.Managed.Scene;
using MortarEngine.Editor.Managed.UI.Details;
using MortarEngine.Editor.Managed.UI.SceneHierarchy;
using MortarEngine.Editor.Managed.UI.Viewport;
using MortarEngine.Editor.Managed.ViewModels;

namespace MortarEngine.Editor.Managed.UI.ActorAssets;

public sealed class ActorAssetEditorViewModel : ViewModelBase
{
    public ActorAssetEditorViewModel(ContentItem asset)
    {
        AssetName = asset.Name;
        // Only the sample scene lists actor assets, so a sample actor stands in for the one in the asset.
        Hierarchy = new SceneHierarchyViewModel(SampleScene.Actors.Where(actor => actor.Children.Count > 0).ToList());
        Details = new DetailsViewModel(Hierarchy);
    }

    public string AssetName { get; }

    public string Title => $"Actor Asset - {AssetName}";

    public SceneHierarchyViewModel Hierarchy { get; }

    public DetailsViewModel Details { get; }

    public ViewportViewModel Viewport { get; } = new();
}
