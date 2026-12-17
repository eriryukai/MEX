// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Dock.Avalonia.Themes;
using Dock.Avalonia.Themes.Fluent;
using MortarEngine.Editor.Managed.Docking;
using MortarEngine.Editor.Managed.Projects;
using MortarEngine.Editor.Managed.Styling;
using MortarEngine.Editor.Managed.UI;
using MortarEngine.Editor.Managed.UI.ProjectBrowser;
using MortarEngine.Editor.Managed.UI.SplashScreen.ViewModels;
using SplashScreenView = MortarEngine.Editor.Managed.UI.SplashScreen.Views.SplashScreen;

namespace MortarEngine.Editor.Managed.Core;

// The editor's composition root, the managed counterpart of Interface::Application:
// it owns the lifetime, wires the styling, and decides which window is the main one:
// the splash screen, then the project browser or the editor.
internal sealed class EditorApp : Application
{
    // Long enough to read the splash screen when there is little to load.
    private static readonly TimeSpan MinimumSplashTime = TimeSpan.FromSeconds(1);

    private IClassicDesktopStyleApplicationLifetime _desktop = null!;
    private StartupOptions _options = null!;

    public static new EditorApp Current => (EditorApp)Application.Current!;

    public override void Initialize()
    {
        RequestedThemeVariant = ThemeVariant.Dark;

        EditorResources.Register(Resources);
        Styles.Add(new FluentTheme());
        Styles.Add(new DockFluentTheme
        {
            DensityStyle = DockDensityStyle.Compact,
            CacheDocumentTabContent = true
        });
        Styles.Add(new EditorStyles());

        // On the application, so that a floated panel finds its view too.
        DataTemplates.Add(new EditorPanelTemplates());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            _desktop = desktop;
            _desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
            _options = StartupOptions.Parse(desktop.Args);
            Start();
        }

        base.OnFrameworkInitializationCompleted();
    }

    // Opens the project and shows the editor for it. Throws ProjectException if it cannot be opened.
    public void OpenProject(string filePath) => ShowEditor(ProjectSystem.Open(filePath));

    public void CreateProject(string location, string name) => ShowEditor(ProjectSystem.Create(location, name));

    // Closes the editor window and goes back to the list of projects.
    public void SwitchProject()
    {
        ShowMainWindow(new ProjectBrowserWindow());
        ProjectSystem.Close();
    }

    private async void Start()
    {
        var splashViewModel = new SplashScreenViewModel();
        ShowMainWindow(new SplashScreenView { DataContext = splashViewModel });

        string? problem = null;
        try
        {
            await RunStartupAsync(splashViewModel);
        }
        catch (OperationCanceledException)
        {
            _desktop.Shutdown();
            return;
        }
        catch (ProjectException error)
        {
            problem = $"{_options.ProjectPath}\n{error.Message}";
        }
        catch (Exception error)
        {
            Trace.WriteLine(error);
            problem = $"The editor could not start: {error.Message}";
        }

        if (_desktop.MainWindow is SplashScreenView)
            ShowMainWindow(new ProjectBrowserWindow(problem));
    }

    // The engine will start here too, behind the splash screen.
    private async Task RunStartupAsync(SplashScreenViewModel splash)
    {
        CancellationToken cancellation = splash.CancellationToken;

        splash.StartupMessage = "Starting editor...";
        await Task.Delay(MinimumSplashTime, cancellation);

        if (_options.ProjectPath == null)
            return;

        splash.StartupMessage = "Opening project...";
        OpenProject(_options.ProjectPath);
    }

    private void ShowEditor(ProjectInfo project)
    {
        EditorPreferences preferences = EditorPreferences.Load();
        preferences.AddRecentProject(project.FilePath);
        preferences.Save();

        ShowMainWindow(new MainWindow(new EditorState(project, _options.ShowSampleScene)));
    }

    // The editor exits when its main window closes, so the new one takes over before the old one goes.
    private void ShowMainWindow(Window window)
    {
        Window? previous = _desktop.MainWindow;
        _desktop.MainWindow = window;
        window.Show();
        previous?.Close();
    }
}
