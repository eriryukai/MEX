// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MortarEngine.Editor.Managed.Scene;

// Made-up content for --sample-scene, so that every panel can be looked at before the engine can fill them.
internal static class SampleScene
{
    private static readonly string[] s_Meshes =
        ["Cube (Primitive)", "Sphere (Primitive)", "Plane (Primitive)", "Models/Crate.glb", "Models/Duck.glb"];

    public static IReadOnlyList<SceneActor> Actors { get; } =
    [
        Actor("Main Camera", ActorKind.Camera, ("0", "3", "-8"), ("15", "0", "0"), "1", Camera()),
        Actor("Sun", ActorKind.DirectionalLight, ("0", "10", "0"), ("50", "-30", "0"), "1", DirectionalLight()),
        Actor("Ground", ActorKind.Plane, ("0", "0", "0"), ("0", "0", "0"), "10", StaticMesh("Plane (Primitive)")),
        new SceneActor
        {
            Name = "Props",
            Uuid = Uuid("Props"),
            Kind = ActorKind.Empty,
            Sections = [Transform(("0", "0", "0"), ("0", "0", "0"), "1")],
            Children =
            [
                Actor("Crate", ActorKind.Cube, ("-2", "0.5", "1"), ("0", "35", "0"), "1", StaticMesh("Models/Crate.glb")),
                Actor("Duck", ActorKind.Cube, ("1.5", "0", "0"), ("0", "180", "0"), "0.5", StaticMesh("Models/Duck.glb")),
                Actor("Spinning Cube", ActorKind.Cube, ("0", "2", "3"), ("0", "0", "0"), "1", StaticMesh("Cube (Primitive)"), Rotator())
            ]
        },
        Actor("Light Probe", ActorKind.Sphere, ("0", "1", "0"), ("0", "0", "0"), "0.25", StaticMesh("Sphere (Primitive)"))
    ];

    public static IReadOnlyList<ContentFolder> Folders { get; } =
    [
        new("Content",
        [
            new("Actors", []),
            new("Levels", []),
            new("Materials", []),
            new("Models", [new("Props", [])]),
            new("Textures", [])
        ])
    ];

    public static IReadOnlyList<ContentItem> Items { get; } =
    [
        Item("Actors", "FOLDER", "Folder"),
        Item("Levels", "FOLDER", "Folder"),
        Item("Materials", "FOLDER", "Folder"),
        Item("Models", "FOLDER", "Folder"),
        Item("Textures", "FOLDER", "Folder"),
        Item("Default.mscene", "LEVEL", "Prefab"),
        Item("Crate.mactor", "ACTOR ASSET", "Prefab"),
        Item("Streetlight.mprefab", "PREFAB", "Prefab"),
        Item("Duck.glb", "STATIC MESH", "GLB"),
        Item("Crate.gltf", "STATIC MESH", "GLTF"),
        Item("Teapot.obj", "STATIC MESH", "OBJ"),
        Item("Wood.mat", "MATERIAL", "Material"),
        Item("Wood_Albedo.png", "TEXTURE", "PNG"),
        Item("Sky.jpg", "TEXTURE", "JPG"),
        Item("Footstep.wav", "AUDIO", "File")
    ];

    public static IReadOnlyList<double> FrameTimes { get; } = Enumerable.Range(0, 240)
        .Select(frame => 14.2 + 1.6 * Math.Sin(frame * 0.21) + 0.9 * Math.Sin(frame * 1.7) + (frame % 61 == 37 ? 12.0 : 0.0) + (frame == 150 ? 24.0 : 0.0))
        .ToArray();

    public static IReadOnlyList<ProfilerZone> Zones { get; } =
    [
        Zone("Application::Tick", 1, 14.213, 14.213),
        Zone("Renderer::BeginFrame", 1, 0.412, 0.412),
        Zone("Scene::Update", 1, 2.871, 2.871),
        Zone("StaticMesh::Draw", 148, 5.926, 0.311),
        Zone("ShadowPass", 4, 2.104, 0.702),
        Zone("ImGui::Render", 1, 0.638, 0.638),
        Zone("Renderer::Present", 1, 1.902, 1.902)
    ];

    private static SceneActor Actor(string name, ActorKind kind, (string, string, string) position,
        (string, string, string) rotation, string scale, params DetailsSection[] components) => new()
    {
        Name = name,
        Uuid = Uuid(name),
        Kind = kind,
        Sections = [Transform(position, rotation, scale), .. components]
    };

    private static DetailsSection Transform((string X, string Y, string Z) position, (string X, string Y, string Z) rotation, string scale) =>
        new("Transform", ActorKind.Empty.Image, false,
        [
            new VectorRow { Label = "Position", X = position.X, Y = position.Y, Z = position.Z },
            new VectorRow { Label = "Rotation", X = rotation.X, Y = rotation.Y, Z = rotation.Z },
            new VectorRow { Label = "Scale", X = scale, Y = scale, Z = scale }
        ]);

    private static DetailsSection StaticMesh(string mesh) => new("Static Mesh", ActorKind.Cube.Image, true,
    [
        new ChoiceRow { Label = "Mesh", Choices = s_Meshes, Selected = mesh },
        new ToggleRow { Label = "Visible", IsOn = true }
    ]);

    private static DetailsSection Camera() => new("Camera", ActorKind.Camera.Image, true,
    [
        new NumberRow { Label = "Field of View", Value = "60" },
        new NumberRow { Label = "Near Clip", Value = "0.1" },
        new NumberRow { Label = "Far Clip", Value = "1000" },
        new ToggleRow { Label = "Primary", IsOn = true }
    ]);

    private static DetailsSection DirectionalLight() => new("Directional Light", ActorKind.DirectionalLight.Image, true,
    [
        new VectorRow { Label = "Color", X = "1", Y = "0.96", Z = "0.9" },
        new NumberRow { Label = "Intensity", Value = "3.5" }
    ]);

    private static DetailsSection Rotator() => new("Rotator", ActorKind.Empty.Image, true,
    [
        new VectorRow { Label = "Axis", X = "0", Y = "1", Z = "0" },
        new NumberRow { Label = "Speed (rad/s)", Value = "1.5" }
    ]);

    private static ContentItem Item(string name, string type, string image) =>
        new(name, type, "Content/" + name, "Editor/ContentBrowser/" + image + ".png");

    private static ProfilerZone Zone(string name, int calls, double total, double max) => new(
        name,
        calls.ToString(CultureInfo.InvariantCulture),
        total.ToString("F3", CultureInfo.InvariantCulture),
        (total / calls).ToString("F3", CultureInfo.InvariantCulture),
        max.ToString("F3", CultureInfo.InvariantCulture));

    // The same on every run.
    private static string Uuid(string name) =>
        name.Aggregate(14695981039346656037UL, (hash, character) => (hash ^ character) * 1099511628211UL)
            .ToString(CultureInfo.InvariantCulture);
}
