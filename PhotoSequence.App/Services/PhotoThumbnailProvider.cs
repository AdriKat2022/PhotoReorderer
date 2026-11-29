using System.IO;
using System.Windows.Media.Imaging;

namespace PhotoSequence.App.Services;

public sealed class PhotoThumbnailProvider
{
    public Task<BitmapSource?> LoadThumbnailAsync(
        string imagePath,
        int maxSize = 240)
    {
        return Task.Run<BitmapSource?>(() =>
        {
            try
            {
                using var stream = new FileStream(
                    imagePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite);

                var bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.DecodePixelWidth = maxSize;
                bitmap.StreamSource = stream;
                bitmap.EndInit();

                bitmap.Freeze();

                return bitmap;
            }
            catch
            {
                // Unsupported format, corrupt file, or inaccessible file.
                return null;
            }
        });
    }
}