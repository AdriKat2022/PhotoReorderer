using System.IO;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using PhotoSequence.Core.Models;

namespace PhotoSequence.App.ViewModels;

public partial class PhotoTileViewModel : ObservableObject
{
    public PhotoItem Photo { get; }

    public string FileName => Path.GetFileName(Photo.ImagePath);

    [ObservableProperty]
    public partial ImageSource? Thumbnail { get; set; }

    public PhotoTileViewModel(PhotoItem photo)
    {
        Photo = photo;
    }
}