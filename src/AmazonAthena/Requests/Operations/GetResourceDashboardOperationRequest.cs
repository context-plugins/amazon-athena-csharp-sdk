using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetResourceDashboard operation.
/// </summary>
public sealed record GetResourceDashboardOperationRequest
{
    public required XAmzTargetGetResourceDashboard XAmzTarget { get; init; }
}
