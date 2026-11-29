using PhotoSequence.Core.Interfaces;
using PhotoSequence.Core.Models;

namespace PhotoSequence.Infrastructure.FileSystem;

public sealed class PhotoScanner : IPhotoScanner
{
    private static readonly HashSet<string> SupportedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".tif", ".tiff",
            ".bmp", ".gif", ".webp",
            ".nef", ".nrw", ".cr2", ".cr3", ".arw",
            ".dng", ".raf", ".orf", ".rw2", ".pef",
            ".srw", ".x3f"
        };

    public Task<IReadOnlyList<PhotoItem>> ScanAsync(string folderPath, CancellationToken cancellationToken = default)
    {
        return Task.Run<IReadOnlyList<PhotoItem>>(() =>
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(folderPath);

            var files = Directory.GetFiles(
                folderPath,
                "*",
                SearchOption.TopDirectoryOnly);

            var photos = files
                .Where(path => SupportedExtensions.Contains(
                    Path.GetExtension(path)))
                .ToList();

            var result = new List<PhotoItem>();

            foreach (var imagePath in photos)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var sidecars = files
                    .Where(path => path.StartsWith(imagePath + ".", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                result.Add(new PhotoItem
                {
                    ImagePath = imagePath,
                    SidecarPaths = sidecars,
                    SortIndex = 0
                });
            }

            var ordered = result
                .OrderBy(p => Path.GetFileName(p.ImagePath), StringComparer.OrdinalIgnoreCase)
                .ToList();

            for (var i = 0; i < ordered.Count; i++)
                ordered[i].SortIndex = i;

            return ordered;
        }, cancellationToken);
    }
}