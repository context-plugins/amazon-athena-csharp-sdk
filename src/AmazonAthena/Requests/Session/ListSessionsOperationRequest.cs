using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Session;

/// <summary>
/// The inputs of the ListSessions operation.
/// </summary>
public sealed record ListSessionsOperationRequest
{
    public required XAmzTargetListSessions XAmzTarget { get; init; }
}
