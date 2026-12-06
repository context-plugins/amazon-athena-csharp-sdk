using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryResults operation.
/// </summary>
public sealed record GetQueryResultsRequest
{
    public required XAmzTargetGetQueryResults XAmzTarget { get; init; }
}
