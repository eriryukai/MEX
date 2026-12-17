// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
namespace MortarEngine.Editor.Managed.Scene;

// A row of the Profiler's table. The times are milliseconds, already formatted.
public sealed record ProfilerZone(string Name, string Calls, string Total, string Average, string Max);
