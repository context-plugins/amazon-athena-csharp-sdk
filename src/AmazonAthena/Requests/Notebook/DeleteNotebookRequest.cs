using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Notebook;

/// <summary>
/// The inputs of the DeleteNotebook operation.
/// </summary>
public sealed record DeleteNotebookRequest
{
    public required XAmzTargetDeleteNotebook XAmzTarget { get; init; }
}
