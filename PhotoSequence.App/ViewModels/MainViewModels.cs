using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PhotoSequence.App.Enums;
using PhotoSequence.App.Services;
using PhotoSequence.Core.Interfaces;
using PhotoSequence.Core.Services;

namespace PhotoSequence.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IFolderPicker _folderPicker;
    private readonly IPhotoScanner _photoScanner;
    private readonly PhotoThumbnailProvider _thumbnailProvider;
    private readonly RenamePlanner _renamePlanner;
    private readonly IFileRenameService _fileRenameService;

    public Action? CloseSortMenu { get; set; }
    public Func<bool> PromptSidecarWarning { get; set; }
    
    public ObservableCollection<PhotoTileViewModel> Photos { get; } = [];
    
    public IReadOnlyList<PhotoSortOption> SortModes { get; } =
    [
        new(PhotoSortMode.FileName, "Filename")
    ];
    
    [ObservableProperty] public partial string SelectedFolder { get; set; } = "No folder selected";
    [ObservableProperty] public partial PhotoTileViewModel? SelectedPhoto { get; set; }
    [ObservableProperty] public partial bool IsLoading { get; set; }
    [ObservableProperty] public partial string StatusMessage { get; set; } = "Open a folder to get started.";
    [ObservableProperty] public partial string FilePrefix { get; set; } = "Photo_";
    [ObservableProperty] public partial bool HasPendingChanges { get; set; }
    [ObservableProperty] public partial bool CanRename { get; set; }
    [ObservableProperty] public partial bool RenameSidecars { get; set; } = true;

    [ObservableProperty] public partial double ThumbnailSize { get; set; } = 180;

    public MainViewModel(IFolderPicker folderPicker,
        IPhotoScanner photoScanner,
        PhotoThumbnailProvider thumbnailProvider,
        RenamePlanner renamePlanner,
        IFileRenameService fileRenameService)
    {
        _folderPicker = folderPicker;
        _photoScanner = photoScanner;
        _thumbnailProvider = thumbnailProvider;
        _renamePlanner = renamePlanner;
        _fileRenameService = fileRenameService;
    }

    [RelayCommand]
    private void SelectSortMode(PhotoSortMode mode)
    {
        SortPhotos(mode);
        CloseSortMenu?.Invoke();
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
        FilePrefix = Path.GetFileName(SelectedFolder) + "_";

        try
        {
            var photos = await _photoScanner.ScanAsync(SelectedFolder);

            foreach (var photo in photos)
            {
                Photos.Add(new PhotoTileViewModel(photo));
            }

            // Load thumbnails one by one for now.
            foreach (var photo in Photos)
            {
                photo.Thumbnail = await _thumbnailProvider.LoadThumbnailAsync(photo.Photo.ImagePath);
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

        StatusMessage = $"{Photos.Count} photos loaded.";
        SelectedPhoto = Photos.FirstOrDefault();
        UpdatePendingChanges();
    }

    [RelayCommand]
    private async Task RenameAsync()
    {
        if (!CanRename || IsLoading)
            return;
        
        IsLoading = true;
        StatusMessage = "Renaming files...";

        try
        {
            var photoItems = Photos
                .Select(photo => photo.Photo)
                .ToList();

            var existingPaths = Directory
                .EnumerateFiles(SelectedFolder)
                .ToList();

            var plan = _renamePlanner.CreatePlan(photoItems, FilePrefix, RenameSidecars, existingPaths);

            if (!plan.IsValid || !plan.HasChanges)
            {
                StatusMessage = plan.Errors.Count > 0
                    ? string.Join(" ", plan.Errors)
                    : "There are no changes to apply.";

                UpdatePendingChanges();
                return;
            }

            // Prompt the user in case there are unhandled sidecars.
            if (plan.TotalSidecarsCount > 0 && !RenameSidecars)
            {
                if (!PromptSidecarWarning.Invoke())
                    return;
            }

            await _fileRenameService.ExecuteAsync(plan);

            StatusMessage = "Files renamed successfully.";

            await LoadPhotosAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Rename failed: {ex.Message}";
            UpdatePendingChanges();
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    public void MovePhoto(PhotoTileViewModel photo, int targetIndex)
    {
        var currentIndex = Photos.IndexOf(photo);

        if (currentIndex < 0 || targetIndex < 0 ||
            targetIndex >= Photos.Count)
        {
            return;
        }

        if (currentIndex == targetIndex)
            return;

        Photos.Move(currentIndex, targetIndex);

        for (var i = 0; i < Photos.Count; i++)
        {
            Photos[i].Photo.SortIndex = i;
        }
        
        UpdatePendingChanges();
    }

    private void UpdatePendingChanges()
    {
        if (Photos.Count == 0 || !Directory.Exists(SelectedFolder))
        {
            HasPendingChanges = false;
            CanRename = false;
            return;
        }

        var photoItems = Photos
            .Select(photo => photo.Photo)
            .ToList();

        var existingPaths = Directory
            .EnumerateFiles(SelectedFolder)
            .ToList();

        var plan = _renamePlanner.CreatePlan(
            photoItems,
            FilePrefix,
            RenameSidecars,
            existingPaths);

        HasPendingChanges = plan.HasChanges;
        CanRename = plan.IsValid && plan.HasChanges;
    }

    private void SortPhotos(PhotoSortMode mode)
    {
        var orderedPhotos = mode switch
        {
            PhotoSortMode.FileName => Photos
                .OrderBy(
                    photo => photo.FileName,
                    StringComparer.OrdinalIgnoreCase)
                .ToList(),

            _ => Photos.ToList()
        };

        for (var targetIndex = 0;
             targetIndex < orderedPhotos.Count;
             targetIndex++)
        {
            var photo = orderedPhotos[targetIndex];
            var currentIndex = Photos.IndexOf(photo);

            if (currentIndex != targetIndex)
                Photos.Move(currentIndex, targetIndex);
        }

        for (var i = 0; i < Photos.Count; i++)
            Photos[i].Photo.SortIndex = i;

        UpdatePendingChanges();
    }
    
    partial void OnFilePrefixChanged(string value)
    {
        UpdatePendingChanges();
    }

    partial void OnRenameSidecarsChanged(bool value)
    {
        UpdatePendingChanges();
    }
}