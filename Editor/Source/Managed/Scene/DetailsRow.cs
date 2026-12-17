// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;

namespace MortarEngine.Editor.Managed.Scene;

// A labelled field in a Details card. Each kind has its own template in DetailsPanel.axaml.
public abstract class DetailsRow
{
    public required string Label { get; init; }
}

public sealed class NumberRow : DetailsRow
{
    public string Value { get; set; } = "0";
}

public sealed class VectorRow : DetailsRow
{
    public string X { get; set; } = "0";
    public string Y { get; set; } = "0";
    public string Z { get; set; } = "0";
}

public sealed class ToggleRow : DetailsRow
{
    public bool IsOn { get; set; }
}

public sealed class ChoiceRow : DetailsRow
{
    public required IReadOnlyList<string> Choices { get; init; }
    public string? Selected { get; set; }
}
