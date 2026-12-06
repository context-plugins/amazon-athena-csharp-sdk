using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NotebookMetadataApi;

/// <summary>
/// The inputs of the UpdateNotebookMetadata operation.
/// </summary>
public sealed record UpdateNotebookMetadataRequest
{
    public required XAmzTargetUpdateNotebookMetadata XAmzTarget { get; init; }
}
