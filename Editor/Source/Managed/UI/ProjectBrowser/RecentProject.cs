// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.IO;

namespace MortarEngine.Editor.Managed.UI.ProjectBrowser;

public sealed record RecentProject(string FilePath)
{
    public string Name => Path.GetFileNameWithoutExtension(FilePath);
}
