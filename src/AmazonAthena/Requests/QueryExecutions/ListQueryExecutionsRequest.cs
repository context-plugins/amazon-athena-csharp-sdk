using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the ListQueryExecutions operation.
/// </summary>
public sealed record ListQueryExecutionsRequest
{
    public required XAmzTargetListQueryExecutions XAmzTarget { get; init; }
}
