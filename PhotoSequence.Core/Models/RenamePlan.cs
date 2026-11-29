namespace PhotoSequence.Core.Models;

public sealed class RenamePlan
{
    public IReadOnlyList<RenameOperation> Operations { get; init; } = [];

    public IReadOnlyList<string> Errors { get; init; } = [];
    
    public int TotalSidecarsCount;
    
    public bool HasChanges => Operations.Count > 0;

    public bool IsValid => Errors.Count == 0;
}