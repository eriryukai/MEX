// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MortarEngine.Editor.Managed.Styling;

namespace MortarEngine.Editor.Managed.UI.Profiler;

// A bar graph of recent frame times (oldest -> newest, left -> right), with 60 FPS / 30 FPS
// reference lines and bars coloured by frame budget.
public sealed class FrameTimeGraph : Control
{
    public static readonly StyledProperty<IReadOnlyList<double>> FrameTimesProperty =
        AvaloniaProperty.Register<FrameTimeGraph, IReadOnlyList<double>>(nameof(FrameTimes), Array.Empty<double>());

    private const double Budget60 = 1000.0 / 60.0;
    private const double Budget30 = 1000.0 / 30.0;
    private const double Inset = 6.0;

    private static readonly IPen s_Line60 = new Pen(EditorTheme.TextMuted, 1, DashStyle.Dash);
    private static readonly IPen s_Line30 = new Pen(EditorTheme.Hover, 1, DashStyle.Dash);

    static FrameTimeGraph()
    {
        AffectsRender<FrameTimeGraph>(FrameTimesProperty);
    }

    public IReadOnlyList<double> FrameTimes
    {
        get => GetValue(FrameTimesProperty);
        set => SetValue(FrameTimesProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(Bounds.Size);
        context.FillRectangle(EditorTheme.PropertyField, bounds);

        double width = bounds.Width - Inset * 2;
        double height = bounds.Height - Inset * 2;
        if (width <= 0 || height <= 0)
            return;

        double bottom = bounds.Height - Inset;
        double peak = FrameTimes.Count > 0 ? FrameTimes.Max() : 0.0;
        // Fits the worst frame, but keeps the 60 FPS line high enough for a smooth run to read clearly.
        double scale = height / Math.Max(peak, Budget60 * 1.5);

        double barWidth = Math.Max(1.0, width / Math.Max(FrameTimes.Count, 1));
        for (int i = 0; i < FrameTimes.Count; i++)
        {
            double time = FrameTimes[i];
            double barHeight = Math.Max(1.0, time * scale);
            IBrush brush = time <= Budget60 ? EditorTheme.FrameGood : time <= Budget30 ? EditorTheme.FrameWarn : EditorTheme.FrameBad;
            context.FillRectangle(brush, new Rect(Inset + i * barWidth, bottom - barHeight, Math.Max(1.0, barWidth - 0.5), barHeight));
        }

        DrawBudget(context, s_Line60, "60 FPS (16.7 ms)", bottom - Budget60 * scale, bounds.Width);
        if (Budget30 * scale <= height)
            DrawBudget(context, s_Line30, "30 FPS (33.3 ms)", bottom - Budget30 * scale, bounds.Width);
    }

    private static void DrawBudget(DrawingContext context, IPen pen, string label, double y, double width)
    {
        context.DrawLine(pen, new Point(Inset, y), new Point(width - Inset, y));

        var text = new FormattedText(label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            Typeface.Default, 10, EditorTheme.Text);
        var origin = new Point(Inset + 2, y - text.Height - 1);
        context.FillRectangle(EditorTheme.PropertyField, new Rect(origin, new Size(text.Width + 4, text.Height)));
        context.DrawText(text, origin);
    }
}
