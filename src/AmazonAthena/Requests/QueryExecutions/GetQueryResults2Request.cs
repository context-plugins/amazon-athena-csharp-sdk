using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the GetQueryResults2 operation.
/// </summary>
public sealed record GetQueryResults2Request
{
    public required XAmzTargetGetQueryResults XAmzTarget { get; init; }
}
