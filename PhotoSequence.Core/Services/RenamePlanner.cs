using PhotoSequence.Core.Models;

namespace PhotoSequence.Core.Services;

public sealed class RenamePlanner
{
    public RenamePlan CreatePlan(
        IReadOnlyList<PhotoItem> photos,
        string prefix,
        string? sidecarExtension,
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

        if (!string.IsNullOrWhiteSpace(sidecarExtension))
        {
            if (!sidecarExtension.StartsWith('.') || sidecarExtension.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                errors.Add("The sidecar extension is invalid.");
                return CreateResult(operations, errors);
            }
        }
        else
        {
            sidecarExtension = null;
        }

        var orderedPhotos = photos
            .OrderBy(photo => photo.SortIndex)
            .ToList();

        var digitCount = orderedPhotos.Count.ToString().Length;

        foreach (var (photo, index) in orderedPhotos.Select((p, i) => (p, i)))
        {
            var number = (index + 1).ToString($"D{digitCount}");

            var directory = Path.GetDirectoryName(photo.ImagePath)!;
            var extension = Path.GetExtension(photo.ImagePath);

            var newImageName = $"{prefix}{number}{extension}";
            var newImagePath = Path.Combine(directory, newImageName);

            AddOperation(operations, photo.ImagePath, newImagePath);

            if (photo.SidecarPath is not null && sidecarExtension is null)
            {
                errors.Add(
                    $"A sidecar exists for '{Path.GetFileName(photo.ImagePath)}', " +
                    "but no sidecar extension is configured.");

                continue;
            }
            
            if (photo.SidecarPath is not null && sidecarExtension is not null)
            {
                var expectedSidecarPath =
                    photo.ImagePath + sidecarExtension;

                if (!string.Equals(
                    photo.SidecarPath,
                    expectedSidecarPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add(
                        $"The sidecar for '{Path.GetFileName(photo.ImagePath)}' " +
                        "does not match the configured extension.");

                    continue;
                }

                AddOperation(operations, photo.SidecarPath, newImagePath + sidecarExtension);
            }
        }

        if (errors.Count > 0)
            return CreateResult([], errors);

        ValidateCollisions(operations, existingPaths, errors);

        return CreateResult(errors.Count == 0 ? operations : [], errors);
    }

    private static void AddOperation(
        ICollection<RenameOperation> operations,
        string source,
        string destination)
    {
        if (!string.Equals(source, destination, StringComparison.OrdinalIgnoreCase))
        {
            operations.Add(new RenameOperation(source, destination));
        }
    }

    private static void ValidateCollisions(
        IReadOnlyList<RenameOperation> operations,
        IEnumerable<string> existingPaths,
        ICollection<string> errors)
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