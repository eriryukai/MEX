// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.IO;

namespace MortarEngine.Editor.Managed.Projects;

// The open project, as the engine read it from its .mproj file.
public sealed record ProjectInfo(
    string Name,
    string FilePath,
    string AssetDirectory,
    bool AutoSave,
    int AutoSaveIntervalSeconds)
{
    public string Directory => Path.GetDirectoryName(FilePath) ?? string.Empty;
}
