using PhotoSequence.Core.Models;

namespace PhotoSequence.Core.Interfaces;

public interface IFileRenameService
{
    public Task ExecuteAsync(RenamePlan plan, CancellationToken cancellationToken = default);
}