// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Threading.Tasks;
using Dock.Model.Controls;
using Dock.Model.Core;
using MortarEngine.Editor.Managed.Core;
using MortarEngine.Editor.Managed.Docking;
using MortarEngine.Editor.Managed.UI.Caption;
using MortarEngine.Editor.Managed.UI.TitleBar;
using MortarEngine.Editor.Managed.UI.Toolbar;
using MortarEngine.Editor.Managed.ViewModels;

namespace MortarEngine.Editor.Managed.UI;

// Root view model for the editor shell. It composes the region view models and owns the
// dock layout, so MainWindow itself stays a thin composition surface.
public sealed class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(EditorState state, WindowCaptionViewModel caption)
    {
        State = state;
        TitleBar = new TitleBarViewModel(state, caption);
        Transport = new TransportViewModel(state);

        var factory = new EditorDockFactory(state);
        Factory = factory;
        Layout = factory.CreateLayout();
        factory.InitLayout(Layout);
    }

    public EditorState State { get; }

    public string Title => $"MortarEngine Editor - {State.Project.Name}";

    public TitleBarViewModel TitleBar { get; }

    public TransportViewModel Transport { get; }

    public IFactory Factory { get; }

    public IRootDock Layout { get; }

    public Task ShutdownAsync()
    {
        if (Layout is IDock dock && dock.Close.CanExecute(null))
            dock.Close.Execute(null);
        return Task.CompletedTask;
    }
}
