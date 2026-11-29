using PhotoSequence.Core.Models;

namespace PhotoSequence.Core.Services;

public sealed class RenamePlanner
{
    public RenamePlan CreatePlan(
        IReadOnlyList<PhotoItem> photos,
        string prefix,
        bool renameSidecars,
        IEnumerable<string> existingPaths)
    {
        var operations = new List<RenameOperation>();
        var errors = new List<string>();

        if (photos.Count == 0)
        {
            errors.Add("There are no photos to rename.");
            return CreateResult(operations, errors);
        }

        if (prefix.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            errors.Add("The prefix contains invalid filename characters.");
            return CreateResult(operations, errors);
        }

        var orderedPhotos = photos
            .OrderBy(photo => photo.SortIndex)
            .ToList();

        var digitCount = orderedPhotos.Count.ToString().Length;

        foreach ((PhotoItem photo, int index) in orderedPhotos.Select((p, i) => (p, i)))
        {
            var directory = Path.GetDirectoryName(photo.ImagePath);
            
            if (string.IsNullOrEmpty(directory))
            {
                errors.Add($"Invalid photo path: {photo.ImagePath}");
                continue;
            }
            
            var number = (index + 1).ToString($"D{digitCount}");

            var extension = Path.GetExtension(photo.ImagePath);

            var newImageName = $"{prefix}{number}{extension}";
            var newImagePath = Path.Combine(directory, newImageName);

            AddOperation(operations, photo.ImagePath, newImagePath);

            if (!renameSidecars)
            {
                if (photo.SidecarPaths.Count > 0);
                // Maybe issue a warning instead of an error.
                // errors.Add((photo.SidecarPaths.Count == 1 ? "A sidecar exists" : "Multiple sidecars exist") +
                //     $" for '{Path.GetFileName(photo.ImagePath)}', but sidecar renaming is disabled.");

                continue;
            }

            foreach (var sidecarPath in photo.SidecarPaths)
            {
                var expectedPrefix = photo.ImagePath + ".";

                if (!sidecarPath.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add(
                        $"Sidecar '{Path.GetFileName(sidecarPath)}' " +
                        $"does not belong to '{Path.GetFileName(photo.ImagePath)}'.");
                    continue;
                }

                var suffix = sidecarPath[photo.ImagePath.Length..];

                AddOperation(operations, sidecarPath, newImagePath + suffix);
            }
        }

        if (errors.Count > 0)
            return CreateResult([], errors);

        ValidateCollisions(operations, existingPaths, errors);

        return CreateResult(errors.Count == 0 ? operations : [], errors);
    }

    private static void AddOperation(ICollection<RenameOperation> operations, string source, string destination)
    {
        if (!string.Equals(source, destination, StringComparison.OrdinalIgnoreCase))
        {
            operations.Add(new RenameOperation(source, destination));
        }
    }

    private static void ValidateCollisions(IReadOnlyList<RenameOperation> operations, IEnumerable<string> existingPaths, ICollection<string> errors)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;

        var sourcePaths = operations
            .Select(operation => operation.SourcePath)
            .ToHashSet(comparer);

        var existing = existingPaths.ToHashSet(comparer);

        var destinations = new HashSet<string>(comparer);

        foreach (var operation in operations)
        {
            // Check the destination wouldn't collide with others.
            if (!destinations.Add(operation.DestinationPath))
            {
                errors.Add(
                    $"Multiple files would be renamed to " +
                    $"'{Path.GetFileName(operation.DestinationPath)}'.");
            }

            // Check if the file still exists.
            if (!existing.Contains(operation.SourcePath))
            {
                errors.Add(
                    $"Source file not found: " +
                    $"'{Path.GetFileName(operation.SourcePath)}'.");
            }

            // Check the destination wouldn't collide with existing files.
            if (existing.Contains(operation.DestinationPath) && !sourcePaths.Contains(operation.DestinationPath))
            {
                errors.Add(
                    $"The destination '{Path.GetFileName(operation.DestinationPath)}' " +
                    "already exists.");
            }
        }
    }

    private static RenamePlan CreateResult(List<RenameOperation> operations, List<string> errors)
    {
        return new RenamePlan
        {
            Operations = operations,
            Errors = errors
        };
    }
}