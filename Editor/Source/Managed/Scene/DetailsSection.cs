// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;

namespace MortarEngine.Editor.Managed.Scene;

// One card in the Details panel: the transform, or a component.
public sealed record DetailsSection(string Title, string Image, bool IsComponent, IReadOnlyList<DetailsRow> Rows);
