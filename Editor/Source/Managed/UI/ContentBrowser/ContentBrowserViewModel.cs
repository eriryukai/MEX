// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System.Collections.Generic;
using Dock.Model.Mvvm.Controls;
using MortarEngine.Editor.Managed.Scene;

namespace MortarEngine.Editor.Managed.UI.ContentBrowser;

// The project's assets. How they are shown works (view style, size, type labels); the files are not read yet.
public sealed class ContentBrowserViewModel : Tool
{
    private ContentViewStyle _viewStyle;
    private double _thumbnailSize = 96;
    private bool _showAssetTypes = true;

    public ContentBrowserViewModel(string assetDirectory, IReadOnlyList<ContentFolder> folders, IReadOnlyList<ContentItem> items)
    {
        AssetDirectory = assetDirectory;
        Folders = folders;
        Items = items;
    }

    public string AssetDirectory { get; }

    public string DisplayPath => $"Project/{AssetDirectory}/";

    public IReadOnlyList<ContentFolder> Folders { get; }

    public IReadOnlyList<ContentItem> Items { get; }

    public bool HasItems => Items.Count > 0;

    public bool IsTiles
    {
        get => _viewStyle == ContentViewStyle.Tiles;
        set => SetViewStyle(ContentViewStyle.Tiles, value);
    }

    public bool IsList
    {
        get => _viewStyle == ContentViewStyle.List;
        set => SetViewStyle(ContentViewStyle.List, value);
    }

    public bool IsColumns
    {
        get => _viewStyle == ContentViewStyle.Columns;
        set => SetViewStyle(ContentViewStyle.Columns, value);
    }

    public double ThumbnailSize
    {
        get => _thumbnailSize;
        set
        {
            if (SetProperty(ref _thumbnailSize, value))
                OnPropertyChanged(nameof(TileSize));
        }
    }

    // The square behind the thumbnail.
    public double TileSize => _thumbnailSize + 8;

    public bool ShowAssetTypes
    {
        get => _showAssetTypes;
        set => SetProperty(ref _showAssetTypes, value);
    }

    // Bound to a group of radio items: the one that is switched off says nothing about the new style.
    private void SetViewStyle(ContentViewStyle style, bool isSelected)
    {
        if (!isSelected || _viewStyle == style)
            return;

        _viewStyle = style;
        OnPropertyChanged(nameof(IsTiles));
        OnPropertyChanged(nameof(IsList));
        OnPropertyChanged(nameof(IsColumns));
    }
}
