using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.WorkGroups;

/// <summary>
/// The inputs of the DeleteWorkGroup operation.
/// </summary>
public sealed record DeleteWorkGroupRequest
{
    public required XAmzTargetDeleteWorkGroup XAmzTarget { get; init; }
}
