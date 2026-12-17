// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using MortarEngine.Editor.Managed.UI.ContentBrowser;
using MortarEngine.Editor.Managed.UI.Details;
using MortarEngine.Editor.Managed.UI.Profiler;
using MortarEngine.Editor.Managed.UI.SceneHierarchy;
using MortarEngine.Editor.Managed.UI.Viewport;

namespace MortarEngine.Editor.Managed.Docking;

// The view of each panel the dock can show.
internal sealed class EditorPanelTemplates : IDataTemplate
{
    public bool Match(object? data) =>
        data is ViewportViewModel or SceneHierarchyViewModel or DetailsViewModel or ContentBrowserViewModel or ProfilerViewModel;

    public Control? Build(object? data)
    {
        Control? view = data switch
        {
            ViewportViewModel => new ViewportPanel(),
            SceneHierarchyViewModel => new SceneHierarchyPanel(),
            DetailsViewModel => new DetailsPanel(),
            ContentBrowserViewModel => new ContentBrowserPanel(),
            ProfilerViewModel => new ProfilerPanel(),
            _ => null
        };

        if (view != null)
            view.DataContext = data;
        return view;
    }
}
