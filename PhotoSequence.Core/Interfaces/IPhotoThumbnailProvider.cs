namespace PhotoSequence.Core.Interfaces;

public interface IPhotoThumbnailProvider
{
    Task<byte[]?> LoadThumbnailAsync(
        string imagePath,
        int maxSize,
        CancellationToken cancellationToken = default);
}