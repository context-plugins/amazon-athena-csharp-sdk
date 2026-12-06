using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NotebookMetadataApi;

/// <summary>
/// The inputs of the ListNotebookMetadata operation.
/// </summary>
public sealed record ListNotebookMetadataRequest
{
    public required XAmzTargetListNotebookMetadata XAmzTarget { get; init; }
}
