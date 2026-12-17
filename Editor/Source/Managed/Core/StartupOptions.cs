// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.IO;
using System.Linq;
using MortarEngine.Editor.Managed.Projects;

namespace MortarEngine.Editor.Managed.Core;

// The command line: Editor.exe [project.mproj] [--sample-scene]
public sealed record StartupOptions(string? ProjectPath, bool ShowSampleScene)
{
    public static StartupOptions Parse(string[]? arguments)
    {
        arguments ??= Array.Empty<string>();

        string? projectPath = arguments.FirstOrDefault(
            argument => argument.EndsWith(ProjectSystem.FileExtension, StringComparison.OrdinalIgnoreCase));
        return new StartupOptions(
            projectPath == null ? null : Path.GetFullPath(projectPath),
            arguments.Contains("--sample-scene", StringComparer.OrdinalIgnoreCase));
    }
}
