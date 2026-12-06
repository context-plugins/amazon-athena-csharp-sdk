using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the ListNotebookSessions operation.
/// </summary>
public sealed record ListNotebookSessionsOperationRequest
{
    public required XAmzTargetListNotebookSessions XAmzTarget { get; init; }
}
