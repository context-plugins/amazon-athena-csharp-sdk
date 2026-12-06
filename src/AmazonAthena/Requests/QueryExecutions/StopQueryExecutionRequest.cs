using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the StopQueryExecution operation.
/// </summary>
public sealed record StopQueryExecutionRequest
{
    public required XAmzTargetStopQueryExecution XAmzTarget { get; init; }
}
