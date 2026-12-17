// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MortarEngine.Editor.Managed.UI.Caption;

public partial class DialogTitleBar : UserControl
{
    public DialogTitleBar()
    {
        InitializeComponent();
        DragRegion.PointerPressed += OnDragRegionPressed;
    }

    private Window? Owner => TopLevel.GetTopLevel(this) as Window;

    private void OnDragRegionPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            Owner?.BeginMoveDrag(e);
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Owner?.Close();
}
