using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Notebook;

/// <summary>
/// The inputs of the ImportNotebook operation.
/// </summary>
public sealed record ImportNotebookRequest
{
    public required XAmzTargetImportNotebook XAmzTarget { get; init; }
}
