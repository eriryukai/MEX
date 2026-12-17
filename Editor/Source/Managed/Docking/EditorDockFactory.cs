// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using System.Linq;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using MortarEngine.Editor.Managed.Core;
using MortarEngine.Editor.Managed.Scene;
using MortarEngine.Editor.Managed.UI.ContentBrowser;
using MortarEngine.Editor.Managed.UI.Details;
using MortarEngine.Editor.Managed.UI.Profiler;
using MortarEngine.Editor.Managed.UI.SceneHierarchy;
using MortarEngine.Editor.Managed.UI.Viewport;

namespace MortarEngine.Editor.Managed.Docking;

// Creates the panels and where they start: the hierarchy on the left, details on the right, and between them the
// viewport above the content browser and the profiler.
public sealed class EditorDockFactory : Factory
{
    // Where a panel starts: its dock, and the side of the parent that dock is on.
    private sealed record PanelHome(ToolDock Dock, IDock Parent, bool IsFirst, double Proportion);

    private readonly EditorState _state;
    private readonly Dictionary<IDockable, PanelHome> _homes = new();

    public EditorDockFactory(EditorState state)
    {
        _state = state;
    }

    public override IRootDock CreateLayout()
    {
        var viewport = new ViewportViewModel { Id = "Viewport", Title = "Viewport", CanClose = false };
        var hierarchy = new SceneHierarchyViewModel(_state.ShowSampleScene ? SampleScene.Actors : [])
        {
            Id = "SceneHierarchy", Title = "Scene Hierarchy", CanClose = false
        };
        var details = new DetailsViewModel(hierarchy) { Id = "Details", Title = "Details", CanClose = false };
        ContentBrowserViewModel contentBrowser = CreateContentBrowser();
        var profiler = new ProfilerViewModel(
            _state.ShowSampleScene ? SampleScene.FrameTimes : [],
            _state.ShowSampleScene ? SampleScene.Zones : [])
        {
            Id = "Profiler", Title = "Profiler", CanClose = false
        };

        var viewportDock = new DocumentDock
        {
            Id = "ViewportDock",
            IsCollapsable = false,
            CanCloseLastDockable = false,
            CanCreateDocument = false,
            EnableWindowDrag = true,
            Proportion = 0.66,
            ActiveDockable = viewport,
            VisibleDockables = CreateList<IDockable>(viewport)
        };
        ToolDock bottomDock = CreateToolDock("BottomDock", Alignment.Bottom, 0.34, contentBrowser, profiler);

        var centerDock = new ProportionalDock
        {
            Id = "CenterDock",
            Orientation = Orientation.Vertical,
            Proportion = 0.62,
            ActiveDockable = viewportDock,
            VisibleDockables = CreateList<IDockable>(viewportDock, CreateSplitter(), bottomDock)
        };

        ToolDock hierarchyDock = CreateToolDock("SceneHierarchyDock", Alignment.Left, 0.18, hierarchy);
        ToolDock detailsDock = CreateToolDock("DetailsDock", Alignment.Right, 0.20, details);

        var mainLayout = new ProportionalDock
        {
            Id = "EditorMainLayout",
            IsCollapsable = false,
            Orientation = Orientation.Horizontal,
            ActiveDockable = centerDock,
            VisibleDockables = CreateList<IDockable>(hierarchyDock, CreateSplitter(), centerDock, CreateSplitter(), detailsDock)
        };

        SetHome(bottomDock, centerDock, isFirst: false);
        SetHome(hierarchyDock, mainLayout, isFirst: true);
        SetHome(detailsDock, mainLayout, isFirst: false);

        IRootDock rootDock = CreateRootDock();
        rootDock.Id = "Root";
        rootDock.Title = "MortarEngine Editor";
        rootDock.IsCollapsable = false;
        rootDock.IsFocusableRoot = true;
        rootDock.VisibleDockables = CreateList<IDockable>(mainLayout);
        rootDock.DefaultDockable = mainLayout;
        rootDock.ActiveDockable = mainLayout;
        return rootDock;
    }

    public override IDockWindow? CreateWindowFrom(IDockable dockable)
    {
        IDockWindow? window = base.CreateWindowFrom(dockable);
        if (window != null)
            window.Title = "MortarEngine Editor";
        return window;
    }

    // The panels cannot be closed, so closing the window of a floated one puts it back where it started.
    public override void CloseWindow(IDockWindow window)
    {
        List<IDockable> panels = window.Layout == null ? [] : FindPanels(window.Layout).ToList();
        base.CloseWindow(window);
        panels.ForEach(ReturnHome);
    }

    private void SetHome(ToolDock dock, IDock parent, bool isFirst)
    {
        foreach (IDockable panel in dock.VisibleDockables!)
            _homes[panel] = new PanelHome(dock, parent, isFirst, dock.Proportion);
    }

    private IEnumerable<IDockable> FindPanels(IDockable dockable)
    {
        if (_homes.ContainsKey(dockable))
            return [dockable];
        return dockable is IDock { VisibleDockables: { } children } ? children.SelectMany(FindPanels) : [];
    }

    private void ReturnHome(IDockable panel)
    {
        PanelHome home = _homes[panel];

        // A dock disappears from the layout when its last panel leaves.
        if (home.Dock.Owner is not IDock owner || owner.VisibleDockables?.Contains(home.Dock) != true)
        {
            int end = home.Parent.VisibleDockables!.Count;
            InsertDockable(home.Parent, CreateSplitter(), home.IsFirst ? 0 : end);
            InsertDockable(home.Parent, home.Dock, home.IsFirst ? 0 : end + 1);
            // The other docks have grown to fill the space, so they add up to 1 without this one.
            home.Dock.Proportion = home.Proportion / (1.0 - home.Proportion);
        }

        AddDockable(home.Dock, panel);
        SetActiveDockable(panel);
    }

    private ContentBrowserViewModel CreateContentBrowser()
    {
        string assetDirectory = _state.Project.AssetDirectory;
        IReadOnlyList<ContentFolder> folders = _state.ShowSampleScene ? SampleScene.Folders : [new ContentFolder(assetDirectory, [])];
        IReadOnlyList<ContentItem> items = _state.ShowSampleScene ? SampleScene.Items : [];

        return new ContentBrowserViewModel(assetDirectory, folders, items)
        {
            Id = "ContentBrowser", Title = "Content Browser", CanClose = false
        };
    }

    private ToolDock CreateToolDock(string id, Alignment alignment, double proportion, params IDockable[] panels) => new()
    {
        Id = id,
        Alignment = alignment,
        GripMode = GripMode.Visible,
        Proportion = proportion,
        ActiveDockable = panels[0],
        VisibleDockables = CreateList(panels)
    };

    private static ProportionalDockSplitter CreateSplitter() => new() { CanResize = true, ResizePreview = true };
}
