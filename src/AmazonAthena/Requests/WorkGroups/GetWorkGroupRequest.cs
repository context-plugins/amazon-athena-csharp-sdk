using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.WorkGroups;

/// <summary>
/// The inputs of the GetWorkGroup operation.
/// </summary>
public sealed record GetWorkGroupRequest
{
    public required XAmzTargetGetWorkGroup XAmzTarget { get; init; }
}
