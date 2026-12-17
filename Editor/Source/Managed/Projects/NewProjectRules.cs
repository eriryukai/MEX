// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.IO;
using System.Linq;

namespace MortarEngine.Editor.Managed.Projects;

// What a new project may be called and where it may go. The rules are Hazelnut's, plus the names Windows refuses.
internal static class NewProjectRules
{
    private static readonly string[] s_ReservedNames =
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    // Why the project cannot be created, or null if it can.
    public static string? GetProblem(string name, string location)
    {
        if (name.Length == 0)
            return "Enter a project name.";
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return "The project name cannot contain any of these characters: \\ / : * ? \" < > |";
        if (name.EndsWith('.') || s_ReservedNames.Contains(name.Split('.')[0].TrimEnd(), StringComparer.OrdinalIgnoreCase))
            return "Windows does not allow that name.";

        if (location.Length == 0)
            return "Choose a project location.";
        if (!Path.IsPathFullyQualified(location) || location.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            return "Enter the full path of the location, for example D:\\Projects.";

        string folder = Path.Combine(location, name);
        if (File.Exists(folder))
            return "A file with that name already exists there.";

        try
        {
            if (Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any())
                return "That folder already exists and is not empty.";
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return error.Message;
        }

        return null;
    }
}
