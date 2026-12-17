// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;

namespace MortarEngine.Editor.Managed.Scene;

// A kind of actor the "Add" menus offer.
public sealed record ActorKind(string Label, string Image)
{
    public static readonly ActorKind Empty = new("Empty Actor", "Editor/Icons/Generic.png");
    public static readonly ActorKind Cube = new("Cube", "Editor/Icons/StaticMesh.png");
    public static readonly ActorKind Sphere = new("Sphere", "Editor/Icons/StaticMesh.png");
    public static readonly ActorKind Plane = new("Plane", "Editor/Icons/StaticMesh.png");
    public static readonly ActorKind Camera = new("Camera", "Editor/Icons/Camera.png");
    public static readonly ActorKind DirectionalLight = new("Directional Light", "Editor/Icons/DirectionalLight.png");

    public static IReadOnlyList<ActorKind> All { get; } = [Empty, Cube, Sphere, Plane, Camera, DirectionalLight];
}
