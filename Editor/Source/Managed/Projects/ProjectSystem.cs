// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Runtime.InteropServices;
using MortarEngine.Editor.Native;

namespace MortarEngine.Editor.Managed.Projects;

// Opens, creates and saves projects with the engine's own project code, which keeps the open project.
// Everything here throws ProjectException when it fails.
internal static class ProjectSystem
{
    public const string FileExtension = ".mproj";

    // The same range Hazelnut allows.
    public const int MinAutoSaveIntervalSeconds = 60;
    public const int MaxAutoSaveIntervalSeconds = 7200;

    // When the file cannot be read, the project that is open stays open.
    public static ProjectInfo Open(string filePath)
    {
        Call(() => EngineInterop.OpenProject(filePath));
        return GetOpenProject();
    }

    // Creates <location>\<name>\<name>.mproj with the project's asset folder, and opens it.
    public static ProjectInfo Create(string location, string name)
    {
        Call(() => EngineInterop.CreateProject(location, name, name));
        return GetOpenProject();
    }

    public static ProjectInfo SaveSettings(bool autoSave, int autoSaveIntervalSeconds)
    {
        Call(() => EngineInterop.SaveProjectSettings(autoSave ? 1 : 0, autoSaveIntervalSeconds));
        return GetOpenProject();
    }

    public static void Close() => EngineInterop.CloseProject();

    private static unsafe ProjectInfo GetOpenProject()
    {
        NativeProject project = default;
        Call(() => EngineInterop.GetProject(out project));

        return new ProjectInfo(
            Marshal.PtrToStringUTF8((IntPtr)project.Name) ?? string.Empty,
            new string(project.FilePath),
            Marshal.PtrToStringUTF8((IntPtr)project.AssetDirectory) ?? string.Empty,
            project.AutoSave != 0,
            project.AutoSaveIntervalSeconds);
    }

    private static unsafe void Call(Func<int> function)
    {
        try
        {
            if (function() != 0)
                return;
        }
        catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        {
            throw new ProjectException(
                "The engine could not be loaded. Build the EditorInterop project, which puts EditorInterop.dll next to the editor.",
                error);
        }

        string? message = Marshal.PtrToStringUTF8((IntPtr)EngineInterop.GetLastError());
        throw new ProjectException(string.IsNullOrEmpty(message) ? "The engine reported an unknown error." : message);
    }
}
