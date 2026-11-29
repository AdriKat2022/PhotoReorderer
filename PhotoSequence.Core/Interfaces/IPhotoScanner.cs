using PhotoSequence.Core.Models;

namespace PhotoSequence.Core.Interfaces;

public interface IPhotoScanner
{
    Task<IReadOnlyList<PhotoItem>> ScanAsync(
        string folderPath,
        string? sidecarExtension,
        CancellationToken cancellationToken = default);
}