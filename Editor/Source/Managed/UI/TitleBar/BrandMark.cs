// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MortarEngine.Editor.Managed.Styling;

namespace MortarEngine.Editor.Managed.UI.TitleBar;

// The editor brand mark. Presentation-only, so it is a tiny reusable control rather than a view model.
public sealed class BrandMark : UserControl
{
    public BrandMark()
    {
        Content = new Image
        {
            Source = EditorTheme.LoadBitmap("Editor/MortarEngine_Logo.png"),
            Width = 36,
            Height = 36,
            Stretch = Stretch.Uniform,
            Margin = new Thickness(0, 0, 2, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
    }
}
