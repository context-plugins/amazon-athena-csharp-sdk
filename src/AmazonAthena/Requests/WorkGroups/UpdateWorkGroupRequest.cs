using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.WorkGroups;

/// <summary>
/// The inputs of the UpdateWorkGroup operation.
/// </summary>
public sealed record UpdateWorkGroupRequest
{
    public required XAmzTargetUpdateWorkGroup XAmzTarget { get; init; }
}
