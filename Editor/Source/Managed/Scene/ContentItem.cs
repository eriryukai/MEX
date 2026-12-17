// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
namespace MortarEngine.Editor.Managed.Scene;

// A file or folder in the Content Browser.
public sealed record ContentItem(string Name, string TypeLabel, string Path, string Image)
{
    public bool IsFolder => TypeLabel == "FOLDER";

    // Actor assets and prefabs open in the actor editor.
    public bool IsActorAsset => TypeLabel is "ACTOR ASSET" or "PREFAB";
}
