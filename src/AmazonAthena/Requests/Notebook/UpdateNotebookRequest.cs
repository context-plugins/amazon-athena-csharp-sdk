using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Notebook;

/// <summary>
/// The inputs of the UpdateNotebook operation.
/// </summary>
public sealed record UpdateNotebookRequest
{
    public required XAmzTargetUpdateNotebook XAmzTarget { get; init; }
}
