using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.WorkGroups;

/// <summary>
/// The inputs of the ListWorkGroups operation.
/// </summary>
public sealed record ListWorkGroupsRequest
{
    public required XAmzTargetListWorkGroups XAmzTarget { get; init; }
}
