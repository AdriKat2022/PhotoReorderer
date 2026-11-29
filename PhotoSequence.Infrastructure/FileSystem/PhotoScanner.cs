using PhotoSequence.Core.Interfaces;
using PhotoSequence.Core.Models;

namespace PhotoSequence.Infrastructure.FileSystem;

public sealed class PhotoScanner : IPhotoScanner
{
    private static readonly HashSet<string> SupportedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            // Common image formats
            ".jpg", ".jpeg", ".png", ".tif", ".tiff",
            ".bmp", ".gif", ".webp",

            // Common camera RAW formats
            ".nef", ".nrw", ".cr2", ".cr3", ".arw",
            ".dng", ".raf", ".orf", ".rw2", ".pef",
            ".srw", ".x3f"
        };

    public Task<IReadOnlyList<PhotoItem>> ScanAsync(
        string folderPath,
        string? sidecarExtension,
        CancellationToken cancellationToken = default)
    {
        return Task.Run<IReadOnlyList<PhotoItem>>(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(
                    $"Folder not found: {folderPath}");

            if (sidecarExtension is not null)
            {
                if (!sidecarExtension.StartsWith('.') ||
                    sidecarExtension.IndexOfAny(
                        Path.GetInvalidFileNameChars()) >= 0)
                {
                    throw new ArgumentException(
                        "Invalid sidecar extension.",
                        nameof(sidecarExtension));
                }
            }

            var files = Directory.EnumerateFiles(
                folderPath,
                "*",
                SearchOption.TopDirectoryOnly);

            var photos = new List<PhotoItem>();

            foreach (var imagePath in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var extension = Path.GetExtension(imagePath);

                if (!SupportedExtensions.Contains(extension))
                    continue;

                string? sidecarPath = null;

                if (sidecarExtension is not null)
                {
                    var expectedSidecar =
                        imagePath + sidecarExtension;

                    if (File.Exists(expectedSidecar))
                        sidecarPath = expectedSidecar;
                }

                photos.Add(new PhotoItem
                {
                    ImagePath = imagePath,
                    SidecarPath = sidecarPath,
                    SortIndex = 0
                });
            }

            var orderedPhotos = photos
                .OrderBy(
                    photo => Path.GetFileName(photo.ImagePath),
                    StringComparer.OrdinalIgnoreCase)
                .ThenBy(
                    photo => Path.GetFileName(photo.ImagePath),
                    StringComparer.Ordinal)
                .ToList();

            for (var i = 0; i < orderedPhotos.Count; i++)
                orderedPhotos[i].SortIndex = i;

            return orderedPhotos;
        }, cancellationToken);
    }
}