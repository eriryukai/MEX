// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Runtime.InteropServices;

namespace MortarEngine.Editor.Native;

// The engine functions the editor calls. The engine runs inside the editor's process: EditorInterop.dll holds the
// engine library and exports these (Editor\Interop\Source\ProjectInterop.cpp). Call them from the UI thread only.
//
// A function that can fail returns 0, and GetLastError says why.
internal static unsafe partial class EngineInterop
{
    private const string Library = "EditorInterop";

    [LibraryImport(Library, EntryPoint = "MortarEditor_GetLastError")]
    public static partial byte* GetLastError();

    [LibraryImport(Library, EntryPoint = "MortarEditor_OpenProject", StringMarshalling = StringMarshalling.Utf16)]
    public static partial int OpenProject(string filePath);

    [LibraryImport(Library, EntryPoint = "MortarEditor_CreateProject")]
    public static partial int CreateProject(
        [MarshalAs(UnmanagedType.LPWStr)] string location,
        [MarshalAs(UnmanagedType.LPWStr)] string folderName,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    [LibraryImport(Library, EntryPoint = "MortarEditor_CloseProject")]
    public static partial void CloseProject();

    [LibraryImport(Library, EntryPoint = "MortarEditor_GetProject")]
    public static partial int GetProject(out NativeProject project);

    [LibraryImport(Library, EntryPoint = "MortarEditor_SaveProjectSettings")]
    public static partial int SaveProjectSettings(int autoSave, int autoSaveIntervalSeconds);
}
