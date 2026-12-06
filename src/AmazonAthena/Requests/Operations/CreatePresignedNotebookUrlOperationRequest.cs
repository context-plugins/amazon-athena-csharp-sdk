using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the CreatePresignedNotebookUrl operation.
/// </summary>
public sealed record CreatePresignedNotebookUrlOperationRequest
{
    public required XAmzTargetCreatePresignedNotebookUrl XAmzTarget { get; init; }
}
