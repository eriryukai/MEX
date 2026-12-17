// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;

namespace MortarEngine.Editor.Managed.Scene;

// A folder in the Content Browser's tree.
public sealed record ContentFolder(string Name, IReadOnlyList<ContentFolder> Children);
