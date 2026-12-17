// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Media;

namespace MortarEngine.Editor.Managed.Styling;

// EditorTheme as application resources: the brushes the XAML views name, and the ones Fluent and Dock read for
// their hover, pressed and selected states. Those states are set on parts inside the control templates, so a style
// on the control itself does not reach them.
internal static class EditorResources
{
    public static void Register(IResourceDictionary resources)
    {
        RegisterEditorBrushes(resources);
        RegisterFluentAccent(resources);
        RegisterFluentStates(resources);
        RegisterDock(resources);
    }

    private static void RegisterEditorBrushes(IResourceDictionary resources)
    {
        resources["EditorWindowBackground"] = EditorTheme.WindowBackground;
        resources["EditorTitleBar"] = EditorTheme.TitleBar;
        resources["EditorBackgroundDark"] = EditorTheme.BackgroundDark;
        resources["EditorSurface"] = EditorTheme.Surface;
        resources["EditorGroupHeader"] = EditorTheme.GroupHeader;
        resources["EditorPropertyField"] = EditorTheme.PropertyField;
        resources["EditorBorder"] = EditorTheme.Border;
        resources["EditorBorderStrong"] = EditorTheme.BorderStrong;
        resources["EditorBorderSubtle"] = EditorTheme.BorderSubtle;
        resources["EditorText"] = EditorTheme.Text;
        resources["EditorTextBright"] = EditorTheme.TextBright;
        resources["EditorTextMuted"] = EditorTheme.TextMuted;
        resources["EditorAccent"] = EditorTheme.Accent;
        resources["EditorDangerText"] = EditorTheme.DangerText;
        resources["EditorViewportBackground"] = EditorTheme.ViewportBackground;
    }

    private static void RegisterFluentAccent(IResourceDictionary resources)
    {
        resources["SystemAccentColor"] = Color.Parse("#EC9E24");
        resources["SystemAccentColorLight1"] = Color.Parse("#EF8948");
        resources["SystemAccentColorLight2"] = Color.Parse("#F2A16E");
        resources["SystemAccentColorLight3"] = Color.Parse("#F6BA93");
        resources["SystemAccentColorDark1"] = Color.Parse("#D35E12");
        resources["SystemAccentColorDark2"] = Color.Parse("#AE4D0F");
        resources["SystemAccentColorDark3"] = Color.Parse("#883C0C");
    }

    private static void RegisterFluentStates(IResourceDictionary resources)
    {
        resources["ScrollBarBackground"] = EditorTheme.ScrollTrack;
        resources["ScrollBarBackgroundPointerOver"] = EditorTheme.ScrollTrack;
        resources["ScrollBarTrackFill"] = Brushes.Transparent;
        resources["ScrollBarTrackFillPointerOver"] = Brushes.Transparent;
        resources["ScrollBarPanningThumbBackground"] = EditorTheme.ScrollThumb;
        resources["ScrollBarThumbBackgroundColor"] = EditorTheme.ScrollThumbHover;
        resources["ScrollBarThumbFillPointerOver"] = EditorTheme.ScrollThumbHover;
        resources["ScrollBarThumbFillPressed"] = EditorTheme.ScrollThumbActive;

        resources["ButtonBackgroundPointerOver"] = EditorTheme.Hover;
        resources["ButtonBackgroundPressed"] = EditorTheme.Pressed;
        resources["ButtonBackgroundDisabled"] = EditorTheme.GroupHeader;
        resources["ButtonForegroundPointerOver"] = EditorTheme.TextBright;
        resources["ButtonForegroundPressed"] = EditorTheme.TextBright;
        resources["ButtonForegroundDisabled"] = EditorTheme.TextMuted;

        resources["AccentButtonBackground"] = EditorTheme.Accent;
        resources["AccentButtonBackgroundPointerOver"] = EditorTheme.AccentHover;
        resources["AccentButtonBackgroundPressed"] = EditorTheme.AccentPressed;
        resources["AccentButtonBackgroundDisabled"] = EditorTheme.GroupHeader;
        resources["AccentButtonForeground"] = Brushes.White;
        resources["AccentButtonForegroundPointerOver"] = Brushes.White;
        resources["AccentButtonForegroundPressed"] = Brushes.White;
        resources["AccentButtonForegroundDisabled"] = EditorTheme.TextMuted;

        resources["TreeViewItemForeground"] = EditorTheme.Text;
        resources["TreeViewItemBackgroundPointerOver"] = EditorTheme.GroupHeader;
        resources["TreeViewItemForegroundPointerOver"] = EditorTheme.TextBright;
        resources["TreeViewItemBackgroundPressed"] = EditorTheme.GroupHeader;
        resources["TreeViewItemForegroundPressed"] = EditorTheme.TextBright;
        resources["TreeViewItemBackgroundSelected"] = EditorTheme.SelectionRow;
        resources["TreeViewItemForegroundSelected"] = EditorTheme.BackgroundDark;
        resources["TreeViewItemBackgroundSelectedPointerOver"] = EditorTheme.SelectionRowHover;
        resources["TreeViewItemForegroundSelectedPointerOver"] = EditorTheme.BackgroundDark;
        resources["TreeViewItemBackgroundSelectedPressed"] = EditorTheme.SelectionRowHover;
        resources["TreeViewItemForegroundSelectedPressed"] = EditorTheme.BackgroundDark;

        resources["MenuFlyoutPresenterBackground"] = EditorTheme.Surface;
        resources["MenuFlyoutPresenterBorderBrush"] = EditorTheme.BorderStrong;
        resources["MenuFlyoutItemBackgroundPointerOver"] = EditorTheme.MenuHover;
        resources["MenuFlyoutItemBackgroundPressed"] = EditorTheme.MenuHover;
        resources["MenuFlyoutItemForegroundPointerOver"] = EditorTheme.TextBright;
        resources["MenuFlyoutItemForegroundPressed"] = EditorTheme.TextBright;
        resources["MenuFlyoutItemForegroundDisabled"] = EditorTheme.TextMuted;
        resources["MenuFlyoutSubItemChevron"] = EditorTheme.TextMuted;
        resources["MenuFlyoutSubItemChevronPointerOver"] = EditorTheme.Text;
        resources["MenuFlyoutSubItemChevronSubMenuOpened"] = EditorTheme.Text;

        resources["TextControlBackgroundPointerOver"] = EditorTheme.PropertyField;
        resources["TextControlBackgroundFocused"] = EditorTheme.PropertyField;
        resources["TextControlBackgroundDisabled"] = EditorTheme.PropertyField;
        resources["TextControlBorderBrushPointerOver"] = EditorTheme.BorderStrong;
        resources["TextControlBorderBrushFocused"] = EditorTheme.Accent;
        resources["TextControlForegroundPointerOver"] = EditorTheme.TextBright;
        resources["TextControlForegroundFocused"] = EditorTheme.TextBright;
        resources["TextControlPlaceholderForeground"] = EditorTheme.TextMuted;

        resources["ComboBoxBackgroundPointerOver"] = EditorTheme.PropertyField;
        resources["ComboBoxBackgroundPressed"] = EditorTheme.PropertyField;
        resources["ComboBoxBorderBrushPointerOver"] = EditorTheme.BorderStrong;
        resources["ComboBoxBorderBrushPressed"] = EditorTheme.Accent;
        resources["ComboBoxDropDownBackground"] = EditorTheme.Surface;
        resources["ComboBoxDropDownBorderBrush"] = EditorTheme.BorderStrong;
        resources["ComboBoxDropDownGlyphForeground"] = EditorTheme.Text;
        resources["ComboBoxItemBackgroundPointerOver"] = EditorTheme.Hover;
        resources["ComboBoxItemBackgroundSelected"] = EditorTheme.SelectionRow;
        resources["ComboBoxItemForegroundSelected"] = EditorTheme.BackgroundDark;
        resources["ComboBoxItemBackgroundSelectedPointerOver"] = EditorTheme.SelectionRowHover;
        resources["ComboBoxItemForegroundSelectedPointerOver"] = EditorTheme.BackgroundDark;
        resources["ComboBoxItemBackgroundSelectedPressed"] = EditorTheme.SelectionRowHover;
        resources["ComboBoxItemForegroundSelectedPressed"] = EditorTheme.BackgroundDark;
    }

    private static void RegisterDock(IResourceDictionary resources)
    {
        resources["DockSurfaceWorkbenchBrush"] = EditorTheme.WindowBackground;
        resources["DockSurfaceSidebarBrush"] = EditorTheme.WindowBackground;
        resources["DockSurfaceEditorBrush"] = EditorTheme.WindowBackground;
        resources["DockSurfacePanelBrush"] = EditorTheme.WindowBackground;
        resources["DockSurfaceHeaderBrush"] = EditorTheme.TitleBar;
        resources["DockSurfaceHeaderActiveBrush"] = EditorTheme.GroupHeader;
        resources["DockBorderSubtleBrush"] = EditorTheme.Border;
        resources["DockBorderStrongBrush"] = EditorTheme.BorderStrong;
        resources["DockDocumentContentBorderBrush"] = EditorTheme.Border;
        resources["DockSeparatorBrush"] = EditorTheme.Border;
        resources["DockSplitterIdleBrush"] = EditorTheme.Splitter;
        resources["DockSplitterHoverBrush"] = EditorTheme.Accent;
        resources["DockSplitterDragBrush"] = EditorTheme.AccentHover;
        resources["DockTabHoverBackgroundBrush"] = EditorTheme.TabHover;
        resources["DockTabActiveBackgroundBrush"] = EditorTheme.TabActive;
        resources["DockTabActiveIndicatorBrush"] = EditorTheme.Accent;
        resources["DockTabForegroundBrush"] = EditorTheme.TextMuted;
        resources["DockTabSelectedForegroundBrush"] = EditorTheme.TextBright;
        resources["DockTabActiveForegroundBrush"] = EditorTheme.TextBright;
        resources["DockDocumentTabSelectedForegroundBrush"] = EditorTheme.TextBright;
        resources["DockDocumentTabPointerOverForegroundBrush"] = EditorTheme.TextBright;
        resources["DockTabCloseHoverBackgroundBrush"] = EditorTheme.Hover;
        resources["DockTargetIndicatorBrush"] = EditorTheme.Accent;
        resources["DockChromeButtonHoverBackgroundBrush"] = EditorTheme.Hover;
        resources["DockChromeButtonPressedBackgroundBrush"] = EditorTheme.Pressed;
        resources["DockChromeButtonDangerHoverBrush"] = EditorTheme.StopRed;
        resources["DockChromeButtonForegroundBrush"] = EditorTheme.TextMuted;
        resources["DockToolChromeIconBrush"] = EditorTheme.TextMuted;
    }
}
