// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace MortarEngine.Editor.Managed.Styling;

// One icon: an image under Resources, or a glyph. The shipped images are white silhouettes, so both are drawn in
// the surrounding text colour and follow it, for example to dark on a selected gold row.
public sealed class EditorIcon : Control
{
    public static readonly StyledProperty<string?> ImageProperty =
        AvaloniaProperty.Register<EditorIcon, string?>(nameof(Image));

    public static readonly StyledProperty<EditorGlyph> GlyphProperty =
        AvaloniaProperty.Register<EditorIcon, EditorGlyph>(nameof(Glyph));

    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<EditorIcon, double>(nameof(Size), 16.0);

    // False for the few images that have their own colours.
    public static readonly StyledProperty<bool> IsTintedProperty =
        AvaloniaProperty.Register<EditorIcon, bool>(nameof(IsTinted), true);

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<EditorIcon>();

    static EditorIcon()
    {
        AffectsMeasure<EditorIcon>(SizeProperty);
        AffectsRender<EditorIcon>(ImageProperty, GlyphProperty, SizeProperty, IsTintedProperty, ForegroundProperty);
    }

    public EditorIcon()
    {
        // Most images are 256 or 512 pixels wide and shown at 14 to 22.
        RenderOptions.SetBitmapInterpolationMode(this, BitmapInterpolationMode.HighQuality);
    }

    public string? Image
    {
        get => GetValue(ImageProperty);
        set => SetValue(ImageProperty, value);
    }

    public EditorGlyph Glyph
    {
        get => GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public bool IsTinted
    {
        get => GetValue(IsTintedProperty);
        set => SetValue(IsTintedProperty, value);
    }

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize) => new(Size, Size);

    public override void Render(DrawingContext context)
    {
        if (!string.IsNullOrEmpty(Image))
            RenderImage(context, Image);
        else if (EditorIcons.GetGeometry(Glyph) is { } geometry)
            RenderGlyph(context, geometry);
    }

    private void RenderImage(DrawingContext context, string path)
    {
        Color tint = (Foreground as ISolidColorBrush)?.Color ?? EditorTheme.TextColor;
        Bitmap? bitmap = IsTinted ? EditorTheme.TintedBitmap(path, tint) : EditorTheme.LoadBitmap(path);
        if (bitmap != null)
            context.DrawImage(bitmap, new Rect(bitmap.Size), Fit(bitmap.Size));
    }

    private void RenderGlyph(DrawingContext context, Geometry geometry)
    {
        Rect source = geometry.Bounds;
        Rect target = Fit(source.Size);
        double scale = target.Width / source.Width;
        Matrix transform = Matrix.CreateTranslation(-source.X, -source.Y)
            * Matrix.CreateScale(scale, scale)
            * Matrix.CreateTranslation(target.X, target.Y);

        using (context.PushTransform(transform))
            context.DrawGeometry(Foreground, null, geometry);
    }

    private Rect Fit(Size content)
    {
        double scale = Math.Min(Size / content.Width, Size / content.Height);
        Size scaled = content * scale;
        return new Rect((Bounds.Width - scaled.Width) / 2, (Bounds.Height - scaled.Height) / 2, scaled.Width, scaled.Height);
    }
}
