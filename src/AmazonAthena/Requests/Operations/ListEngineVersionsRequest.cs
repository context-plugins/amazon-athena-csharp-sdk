using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the ListEngineVersions operation.
/// </summary>
public sealed record ListEngineVersionsRequest
{
    public required XAmzTargetListEngineVersions XAmzTarget { get; init; }
}
