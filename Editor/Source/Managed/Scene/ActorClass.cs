// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;

namespace MortarEngine.Editor.Managed.Scene;

// A class a new actor asset can start from. These are the ones V2 had built in.
public sealed record ActorClass(string Name, string Image, IReadOnlyList<ActorClass> Children)
{
    public static IReadOnlyList<ActorClass> All { get; } =
    [
        new("Actor", ActorKind.Empty.Image,
        [
            new(ActorKind.Camera.Label, ActorKind.Camera.Image, []),
            new(ActorKind.DirectionalLight.Label, ActorKind.DirectionalLight.Image, []),
            new("Static Mesh Actor", ActorKind.Cube.Image,
            [
                new(ActorKind.Cube.Label, ActorKind.Cube.Image, []),
                new(ActorKind.Plane.Label, ActorKind.Plane.Image, []),
                new(ActorKind.Sphere.Label, ActorKind.Sphere.Image, [])
            ])
        ])
    ];
}
