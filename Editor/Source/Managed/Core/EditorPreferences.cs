// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MortarEngine.Editor.Managed.Core;

// What the editor remembers between runs, in %APPDATA%\MortarEngine\Editor\EditorPreferences.json.
// Hazelnut keeps its own list of recent projects.
public sealed class EditorPreferences
{
    private const int MaxRecentProjects = 10;

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MortarEngine", "Editor", "EditorPreferences.json");

    // Newest first.
    public List<string> RecentProjects { get; set; } = new();

    // Unreadable preferences are not worth stopping the editor for: start with empty ones.
    public static EditorPreferences Load()
    {
        try
        {
            if (File.Exists(FilePath)
                && JsonSerializer.Deserialize<EditorPreferences>(File.ReadAllText(FilePath)) is { RecentProjects: not null } preferences)
            {
                preferences.RecentProjects = preferences.RecentProjects.Where(File.Exists).ToList();
                return preferences;
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            Trace.WriteLine(error);
        }

        return new EditorPreferences();
    }

    public void AddRecentProject(string filePath)
    {
        RecentProjects.RemoveAll(path => string.Equals(path, filePath, StringComparison.OrdinalIgnoreCase));
        RecentProjects.Insert(0, filePath);
        if (RecentProjects.Count > MaxRecentProjects)
            RecentProjects.RemoveRange(MaxRecentProjects, RecentProjects.Count - MaxRecentProjects);
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Trace.WriteLine(error);
        }
    }
}
