using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the ListSystemTableStatuses operation.
/// </summary>
public sealed record ListSystemTableStatusesRequest
{
    public required XAmzTargetListSystemTableStatuses XAmzTarget { get; init; }
}
