// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;

namespace MortarEngine.Editor.Managed.Styling;

// The icon of the editor's windows in the taskbar and in Alt+Tab.
internal static class EditorWindowIcon
{
    public static WindowIcon? Load() =>
        EditorTheme.LoadBitmap("Editor/MortarEngine_IconAppLogo.png") is { } logo ? new WindowIcon(logo) : null;
}
