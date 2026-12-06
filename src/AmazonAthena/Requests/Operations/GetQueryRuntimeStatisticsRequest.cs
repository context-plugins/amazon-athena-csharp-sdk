using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryRuntimeStatistics operation.
/// </summary>
public sealed record GetQueryRuntimeStatisticsRequest
{
    public required XAmzTargetGetQueryRuntimeStatistics XAmzTarget { get; init; }
}
