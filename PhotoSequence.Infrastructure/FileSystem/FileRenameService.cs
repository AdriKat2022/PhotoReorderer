using PhotoSequence.Core.Interfaces;
using PhotoSequence.Core.Models;

namespace PhotoSequence.Infrastructure.FileSystem;

public sealed class FileRenameService : IFileRenameService
{
    public Task ExecuteAsync(RenamePlan plan, CancellationToken cancellationToken = default)
    {
        return Task.Run(
            () => Execute(plan, cancellationToken),
            cancellationToken);
    }

    private static void Execute(RenamePlan plan, CancellationToken cancellationToken)
    {
        if (!plan.IsValid)
            throw new InvalidOperationException("Cannot execute an invalid rename plan.");

        if (!plan.HasChanges)
            return;

        var staged = new List<(string Temporary, string Destination)>();
        var completed = new List<(string Temporary, string Destination)>();

        try
        {
            // Phase 1: move every source to a unique temporary path.
            foreach (var operation in plan.Operations)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!File.Exists(operation.SourcePath))
                    throw new FileNotFoundException("Source file no longer exists.", operation.SourcePath);

                var directory = Path.GetDirectoryName(operation.SourcePath)!;

                string temporaryPath;

                do
                {
                    temporaryPath = Path.Combine(directory, $".photosequence-{Guid.NewGuid():N}.tmp");
                }
                while (File.Exists(temporaryPath));

                File.Move(operation.SourcePath, temporaryPath);

                staged.Add((temporaryPath, operation.DestinationPath));
            }

            // Phase 2: move every temporary file to its final destination.
            foreach (var item in staged)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (File.Exists(item.Destination))
                    throw new IOException($"Destination appeared during rename: {item.Destination}");

                File.Move(item.Temporary, item.Destination);

                completed.Add(item);
            }
        }
        catch (Exception originalException)
        {
            var rollbackErrors = new List<string>();

            // First move completed destinations back to temporary paths.
            foreach (var item in completed.AsEnumerable().Reverse())
            {
                try
                {
                    if (File.Exists(item.Destination))
                        File.Move(item.Destination, item.Temporary);
                }
                catch (Exception ex)
                {
                    rollbackErrors.Add(ex.Message);
                }
            }

            // Then restore all staged files to their original paths.
            foreach (var item in staged.AsEnumerable().Reverse())
            {
                try
                {
                    var operation = plan.Operations.First(
                        op => string.Equals(
                            Path.GetFullPath(op.DestinationPath),
                            Path.GetFullPath(item.Destination),
                            StringComparison.OrdinalIgnoreCase));

                    if (File.Exists(item.Temporary))
                        File.Move(item.Temporary, operation.SourcePath);
                }
                catch (Exception ex)
                {
                    rollbackErrors.Add(ex.Message);
                }
            }

            if (rollbackErrors.Count > 0)
            {
                throw new AggregateException(
                    "The rename failed, and some files could not be restored. " +
                    "Check the folder carefully. " +
                    string.Join(" | ", rollbackErrors),
                    originalException);
            }

            throw new IOException(
                "The rename failed. Original filenames were restored.",
                originalException);
        }
    }
}