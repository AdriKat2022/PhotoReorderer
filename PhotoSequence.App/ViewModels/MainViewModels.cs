using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PhotoSequence.App.Services;
using PhotoSequence.Core.Interfaces;

namespace PhotoSequence.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IFolderPicker _folderPicker;
    private readonly IPhotoScanner _photoScanner;
    private readonly PhotoThumbnailProvider _thumbnailProvider;

    public ObservableCollection<PhotoTileViewModel> Photos { get; } = [];

    [ObservableProperty]
    private string selectedFolder = "No folder selected";

    [ObservableProperty]
    private PhotoTileViewModel? selectedPhoto;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string statusMessage = "Open a folder to get started.";

    // Leave empty to start without sidecar detection.
    [ObservableProperty]
    private string sidecarExtension = "";

    public MainViewModel(
        IFolderPicker folderPicker,
        IPhotoScanner photoScanner,
        PhotoThumbnailProvider thumbnailProvider)
    {
        _folderPicker = folderPicker;
        _photoScanner = photoScanner;
        _thumbnailProvider = thumbnailProvider;
    }

    [RelayCommand]
    private async Task BrowseFolderAsync()
    {
        var folder = _folderPicker.PickFolder();

        if (string.IsNullOrWhiteSpace(folder))
            return;

        SelectedFolder = folder;

        await LoadPhotosAsync();
    }

    [RelayCommand]
    private async Task LoadPhotosAsync()
    {
        if (!Directory.Exists(SelectedFolder))
            return;

        IsLoading = true;
        Photos.Clear();
        SelectedPhoto = null;
        StatusMessage = "Loading photos...";

        try
        {
            var extension = string.IsNullOrWhiteSpace(SidecarExtension)
                ? null
                : SidecarExtension.Trim();

            var photos = await _photoScanner.ScanAsync(
                SelectedFolder,
                extension);

            foreach (var photo in photos)
            {
                Photos.Add(new PhotoTileViewModel(photo));
            }

            // Load thumbnails one by one for now.
            foreach (var photo in Photos)
            {
                photo.Thumbnail =
                    await _thumbnailProvider.LoadThumbnailAsync(
                        photo.Photo.ImagePath);
            }

            StatusMessage = $"{Photos.Count} photos loaded.";

            SelectedPhoto = Photos.FirstOrDefault();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not load photos: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}