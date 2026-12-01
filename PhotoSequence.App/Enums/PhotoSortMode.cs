namespace PhotoSequence.App.Enums;

public enum PhotoSortMode
{
    FileName
}


public static class PhotoSortModeExtensions
{
    public static string GetDisplayName(this PhotoSortMode mode)
    {
        return mode switch
        {
            PhotoSortMode.FileName => "Filename",
            _ => mode.ToString()
        };
    }
}