using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the GetQueryExecution operation.
/// </summary>
public sealed record GetQueryExecutionRequest
{
    public required XAmzTargetGetQueryExecution XAmzTarget { get; init; }
}
