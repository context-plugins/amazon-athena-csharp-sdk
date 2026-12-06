using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Notebook;

/// <summary>
/// The inputs of the CreateNotebook operation.
/// </summary>
public sealed record CreateNotebookRequest
{
    public required XAmzTargetAmazonAthenaNotebookApi XAmzTarget { get; init; }
}
