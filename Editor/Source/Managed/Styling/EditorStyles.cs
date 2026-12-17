// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Dock.Avalonia.Controls;

namespace MortarEngine.Editor.Managed.Styling;

// The look of the controls at rest, and of the editor's own button classes. The hover, pressed and selected colours
// of the stock controls are resources, see EditorResources.
internal sealed class EditorStyles : Styles
{
    public EditorStyles()
    {
        // Set on the window and inherited, so a selected row or an accent button can give its text another colour.
        Add(Make(x => x.Is<TopLevel>(),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.FontFamilyProperty, EditorTheme.UiFont)));

        AddButtons();
        AddInputs();
        AddItems();
        AddMenusAndPopups();
        AddTabs();
        AddTooltip();
        AddPanels();
    }

    private void AddButtons()
    {
        // Default button: ImGuiCol_Button ImColor(56,56,56,200) - flat, borderless.
        Add(Make(x => x.OfType<Button>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.ButtonFace),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.BorderThicknessProperty, new Thickness(0)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(4)),
            (TemplatedControl.PaddingProperty, new Thickness(10, 5)),
            (TemplatedControl.FontSizeProperty, 12.0)));

        Add(Make(x => x.OfType<Button>().Class("accent"),
            (TemplatedControl.BackgroundProperty, EditorTheme.Accent),
            (TemplatedControl.ForegroundProperty, Brushes.White),
            (TemplatedControl.PaddingProperty, new Thickness(12, 5))));

        // Flat toolbar button (icon buttons in toolbars/overlays).
        Add(Make(x => x.OfType<Button>().Class("toolbar"),
            (TemplatedControl.BackgroundProperty, Brushes.Transparent),
            (TemplatedControl.PaddingProperty, new Thickness(7, 5))));
        Add(Make(x => x.OfType<Button>().Class("toolbar").Class(":disabled").Template().OfType<ContentPresenter>().Name("PART_ContentPresenter"),
            (ContentPresenter.BackgroundProperty, Brushes.Transparent)));

        // One of a group of tools. The selected one is tinted like an active tab.
        Add(Make(x => x.OfType<RadioButton>().Class("tool"),
            (TemplatedControl.BackgroundProperty, Brushes.Transparent),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.BorderThicknessProperty, new Thickness(0)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(4)),
            (TemplatedControl.PaddingProperty, new Thickness(6, 5))));
        AddPartColors(x => x.OfType<RadioButton>().Class("tool").Class(":pointerover"), EditorTheme.Hover, EditorTheme.TextBright);
        AddPartColors(x => x.OfType<RadioButton>().Class("tool").Class(":checked"), EditorTheme.TabActive, EditorTheme.TextBright);

        // Custom window caption buttons (min / max / close in our undecorated title bar).
        Add(Make(x => x.OfType<Button>().Class("caption"),
            (TemplatedControl.BackgroundProperty, Brushes.Transparent),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(0)),
            (TemplatedControl.PaddingProperty, new Thickness(0))));

        // Close button turns red on hover, like a standard window control.
        AddPartColors(x => x.OfType<Button>().Class("caption-close").Class(":pointerover"), EditorTheme.StopRed, Brushes.White);
        AddPartColors(x => x.OfType<Button>().Class("caption-close").Class(":pressed"), EditorTheme.StopRedHover, Brushes.White);
    }

    private void AddInputs()
    {
        Add(Make(x => x.OfType<TextBox>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.PropertyField),
            (TemplatedControl.ForegroundProperty, EditorTheme.TextBright),
            (TemplatedControl.BorderBrushProperty, EditorTheme.Border),
            (TemplatedControl.BorderThicknessProperty, new Thickness(1)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(3)),
            (TemplatedControl.FontSizeProperty, 12.0),
            (TemplatedControl.PaddingProperty, new Thickness(6, 3)),
            (Layoutable.MinHeightProperty, 24.0),
            (TextBox.VerticalContentAlignmentProperty, VerticalAlignment.Center),
            (TextBox.CaretBrushProperty, EditorTheme.TextBright)));

        Add(Make(x => x.OfType<CheckBox>(),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (Layoutable.MinHeightProperty, 24.0)));
        // Flat square box: #0F0F0F field with a #1A1A1A outline, accent fill and a light
        // tick when checked (ImGuiCol_CheckMark = text).
        Add(Make(x => x.OfType<CheckBox>().Template().OfType<Border>().Name("NormalRectangle"),
            (Border.BackgroundProperty, EditorTheme.PropertyField),
            (Border.BorderBrushProperty, EditorTheme.Border)));
        Add(Make(x => x.OfType<CheckBox>().Class(":pointerover").Template().OfType<Border>().Name("NormalRectangle"),
            (Border.BackgroundProperty, EditorTheme.PropertyField),
            (Border.BorderBrushProperty, EditorTheme.BorderStrong)));
        Add(Make(x => x.OfType<CheckBox>().Class(":checked").Template().OfType<Border>().Name("NormalRectangle"),
            (Border.BackgroundProperty, EditorTheme.Accent),
            (Border.BorderBrushProperty, EditorTheme.Accent)));
        Add(Make(x => x.OfType<CheckBox>().Template().OfType<Path>().Name("CheckGlyph"),
            (Shape.FillProperty, EditorTheme.CheckMark)));

        Add(Make(x => x.OfType<ComboBox>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.PropertyField),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.BorderBrushProperty, EditorTheme.Border),
            (TemplatedControl.BorderThicknessProperty, new Thickness(1)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(3)),
            (TemplatedControl.FontSizeProperty, 12.0),
            (TemplatedControl.PaddingProperty, new Thickness(6, 3)),
            (Layoutable.MinHeightProperty, 24.0),
            (Layoutable.HorizontalAlignmentProperty, HorizontalAlignment.Stretch)));
    }

    private void AddItems()
    {
        // Selected rows are filled solid gold with dark text, exactly like
        // ContentBrowserPanel; hover darkens the gold instead of tinting it blue.
        Add(Make(x => x.OfType<TreeViewItem>(),
            (TemplatedControl.PaddingProperty, new Thickness(2, 1)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(3)),
            (Layoutable.MinHeightProperty, 24.0)));
        // Fluent means to do this itself, but looks for the presenter one level too high in its template.
        Add(Make(x => x.OfType<TreeViewItem>().Class(":selected").Template().OfType<ContentPresenter>().Name("PART_HeaderPresenter"),
            (ContentPresenter.ForegroundProperty, EditorTheme.BackgroundDark)));
        Add(Make(x => x.OfType<TreeViewItem>().Class(":selected").Template().OfType<ToggleButton>().Name("PART_ExpandCollapseChevron").Template().OfType<Path>().Name("ChevronPath"),
            (Shape.FillProperty, EditorTheme.BackgroundDark)));

        Add(Make(x => x.OfType<ListBox>(),
            (TemplatedControl.BackgroundProperty, Brushes.Transparent),
            (TemplatedControl.BorderThicknessProperty, new Thickness(0))));
        Add(Make(x => x.OfType<ListBoxItem>(),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(3)),
            (TemplatedControl.PaddingProperty, new Thickness(6, 3))));
        AddPartColors(x => x.OfType<ListBoxItem>().Class(":pointerover"), EditorTheme.GroupHeader, EditorTheme.TextBright);
        AddPartColors(x => x.OfType<ListBoxItem>().Class(":selected"), EditorTheme.SelectionRow, EditorTheme.BackgroundDark);
        AddPartColors(x => x.OfType<ListBoxItem>().Class(":selected").Class(":pointerover"), EditorTheme.SelectionRowHover, EditorTheme.BackgroundDark);

        Add(Make(x => x.OfType<GridSplitter>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.Splitter)));
    }

    private void AddMenusAndPopups()
    {
        // The menubar sits directly on the titlebar gradient, so it paints nothing itself.
        Add(Make(x => x.OfType<Menu>(),
            (TemplatedControl.BackgroundProperty, Brushes.Transparent)));

        Add(Make(x => x.OfType<MenuItem>(),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.PaddingProperty, new Thickness(8, 4)),
            (TemplatedControl.FontSizeProperty, 12.0)));

        // UI_DrawMenubar: an entry with its dropdown open fills with the accent at 50%
        // saturation and flips its label to backgroundDark.
        Add(Make(x => x.OfType<MenuItem>().Class(":open").Template().OfType<Border>().Name("PART_LayoutRoot"),
            (Border.BackgroundProperty, EditorTheme.MenuOpen)));
        Add(Make(x => x.OfType<MenuItem>().Class(":open").Template().OfType<ContentPresenter>().Name("PART_HeaderPresenter"),
            (ContentPresenter.ForegroundProperty, EditorTheme.BackgroundDark)));

        // Flyout / context-menu surfaces.
        Add(Make(x => x.OfType<MenuFlyoutPresenter>(),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(5))));
        Add(Make(x => x.OfType<FlyoutPresenter>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.Surface),
            (TemplatedControl.BorderBrushProperty, EditorTheme.BorderStrong),
            (TemplatedControl.BorderThicknessProperty, new Thickness(1)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(5))));
        Add(Make(x => x.OfType<ContextMenu>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.Surface),
            (TemplatedControl.BorderBrushProperty, EditorTheme.BorderStrong),
            (TemplatedControl.BorderThicknessProperty, new Thickness(1)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(5))));
    }

    private void AddTabs()
    {
        // Hazel tab fills: ImGuiCol_TabHovered = ImColor(255,225,135,30),
        // ImGuiCol_TabActive = ImColor(255,225,135,60). Document and tool tabs use the
        // same three-state fill so they read as one system.
        Add(Make(x => x.OfType<DocumentTabStripItem>().Class(":selected"),
            (TemplatedControl.BackgroundProperty, EditorTheme.TabActive),
            (TemplatedControl.ForegroundProperty, EditorTheme.TextBright)));
        Add(Make(x => x.OfType<ToolTabStripItem>().Class(":selected"),
            (TemplatedControl.BackgroundProperty, EditorTheme.TabActive),
            (TemplatedControl.ForegroundProperty, EditorTheme.TextBright)));

        // The small buttons in a panel's header are Dock's, not ours: undo the default button look.
        Add(Make(x => x.OfType<ToolChromeControl>().Template().OfType<Button>(),
            (TemplatedControl.BackgroundProperty, Brushes.Transparent),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(2)),
            (TemplatedControl.PaddingProperty, new Thickness(3))));
    }

    private void AddTooltip()
    {
        Add(Make(x => x.OfType<ToolTip>(),
            (TemplatedControl.BackgroundProperty, EditorTheme.Surface),
            (TemplatedControl.ForegroundProperty, EditorTheme.Text),
            (TemplatedControl.BorderBrushProperty, EditorTheme.BorderStrong),
            (TemplatedControl.BorderThicknessProperty, new Thickness(1)),
            (TemplatedControl.CornerRadiusProperty, new CornerRadius(4)),
            (TemplatedControl.FontSizeProperty, 12.0)));
    }

    // The building blocks the panels and windows share.
    private void AddPanels()
    {
        Add(Make(x => x.OfType<Border>().Class("panel-toolbar"),
            (Border.BackgroundProperty, EditorTheme.BackgroundDark),
            (Border.PaddingProperty, new Thickness(6, 4))));

        Add(Make(x => x.OfType<Border>().Class("card"),
            (Border.BackgroundProperty, EditorTheme.BackgroundDark),
            (Border.BorderBrushProperty, EditorTheme.BorderStrong),
            (Border.BorderThicknessProperty, new Thickness(1)),
            (Border.CornerRadiusProperty, new CornerRadius(4)),
            (Visual.ClipToBoundsProperty, true)));
        Add(Make(x => x.OfType<Border>().Class("card-header"),
            (Border.BackgroundProperty, EditorTheme.GroupHeader),
            (Border.PaddingProperty, new Thickness(8, 4)),
            (Layoutable.MinHeightProperty, 28.0)));

        Add(Make(x => x.OfType<TextBlock>().Class("title"),
            (TextBlock.ForegroundProperty, EditorTheme.TextBright),
            (TextBlock.FontSizeProperty, 22.0),
            (TextBlock.FontWeightProperty, FontWeight.SemiBold)));
        Add(Make(x => x.OfType<TextBlock>().Class("heading"),
            (TextBlock.ForegroundProperty, EditorTheme.TextBright),
            (TextBlock.FontSizeProperty, 12.0),
            (TextBlock.FontWeightProperty, FontWeight.SemiBold),
            (Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center)));
        Add(Make(x => x.OfType<TextBlock>().Class("label"),
            (TextBlock.FontSizeProperty, 12.0),
            (Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center)));
        Add(Make(x => x.OfType<TextBlock>().Class("muted"),
            (TextBlock.ForegroundProperty, EditorTheme.TextMuted),
            (TextBlock.FontSizeProperty, 12.0)));
        Add(Make(x => x.OfType<TextBlock>().Class("error"),
            (TextBlock.ForegroundProperty, EditorTheme.DangerText),
            (TextBlock.FontSizeProperty, 12.0),
            (TextBlock.TextWrappingProperty, TextWrapping.Wrap)));
    }

    // Colours a button-like control in one of its states. Fluent sets them on the presenter inside the template.
    private void AddPartColors(Func<Selector?, Selector> state, IBrush background, IBrush foreground)
    {
        Add(Make(x => state(x).Template().OfType<ContentPresenter>().Name("PART_ContentPresenter"),
            (ContentPresenter.BackgroundProperty, background),
            (ContentPresenter.ForegroundProperty, foreground)));
    }

    private static Style Make(Func<Selector?, Selector> selector, params (AvaloniaProperty Property, object? Value)[] setters)
    {
        var style = new Style(selector);
        foreach (var (property, value) in setters)
            style.Setters.Add(new Setter(property, value));
        return style;
    }
}
