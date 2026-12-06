using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.WorkGroups;

/// <summary>
/// The inputs of the CreateWorkGroup operation.
/// </summary>
public sealed record CreateWorkGroupRequest
{
    public required XAmzTargetAmazonAthenaWorkGroupsApi XAmzTarget { get; init; }
}
