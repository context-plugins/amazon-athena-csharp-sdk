using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the StartQueryExecution operation.
/// </summary>
public sealed record StartQueryExecutionRequest
{
    public required XAmzTargetStartQueryExecution XAmzTarget { get; init; }
}
