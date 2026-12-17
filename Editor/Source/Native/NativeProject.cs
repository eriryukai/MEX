// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Runtime.InteropServices;

namespace MortarEngine.Editor.Native;

// SEditorProject in ProjectInterop.cpp. The strings belong to the engine: copy them before the next call.
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct NativeProject
{
    public char* FilePath;
    public byte* Name;
    public byte* AssetDirectory;
    public int AutoSave;
    public int AutoSaveIntervalSeconds;
}
