using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NotebookMetadataApi;

/// <summary>
/// The inputs of the GetNotebookMetadata operation.
/// </summary>
public sealed record GetNotebookMetadataRequest
{
    public required XAmzTargetAmazonAthenaNotebookMetadataApi XAmzTarget { get; init; }
}
