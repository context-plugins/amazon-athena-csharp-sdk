using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the GetQueryRuntimeStatistics2 operation.
/// </summary>
public sealed record GetQueryRuntimeStatistics2Request
{
    public required XAmzTargetGetQueryRuntimeStatistics XAmzTarget { get; init; }
}
