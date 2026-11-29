namespace PhotoSequence.Core.Models;

public sealed class PhotoItem
{
    public required string ImagePath { get; init; }

    // Null when no matching sidecar exists.
    public IReadOnlyList<string> SidecarPaths { get; init; } = [];

    // Position in the current photo sequence.
    public int SortIndex { get; set; }
}