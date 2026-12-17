// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using System.Linq;

namespace MortarEngine.Editor.Managed.Scene;

// One row of the Scene Hierarchy, and what Details shows when it is selected.
public sealed class SceneActor
{
    public required string Name { get; init; }
    public required string Uuid { get; init; }
    public required ActorKind Kind { get; init; }
    public IReadOnlyList<DetailsSection> Sections { get; init; } = [];
    public IReadOnlyList<SceneActor> Children { get; init; } = [];

    // The actor and everything below it.
    public int Count => 1 + Children.Sum(child => child.Count);
}
