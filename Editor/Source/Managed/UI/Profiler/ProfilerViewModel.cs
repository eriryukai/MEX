// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Dock.Model.Mvvm.Controls;
using MortarEngine.Editor.Managed.Scene;

namespace MortarEngine.Editor.Managed.UI.Profiler;

// The time of recent frames, and the zones of the last one.
public sealed class ProfilerViewModel : Tool
{
    public ProfilerViewModel(IReadOnlyList<double> frameTimes, IReadOnlyList<ProfilerZone> zones)
    {
        FrameTimes = frameTimes;
        Zones = zones;

        if (frameTimes.Count > 0)
        {
            Summary = string.Create(CultureInfo.InvariantCulture,
                $"{1000.0 / frameTimes.Average():F1} FPS   •   {frameTimes[^1]:F2} ms/frame");
            Description = string.Create(CultureInfo.InvariantCulture, $"{frameTimes.Count:N0} frames captured");
        }
    }

    public IReadOnlyList<double> FrameTimes { get; }

    public IReadOnlyList<ProfilerZone> Zones { get; }

    public bool HasZones => Zones.Count > 0;

    public string Summary { get; } = "Profiler";

    public string Description { get; } = "The engine does not send frame times yet.";
}
