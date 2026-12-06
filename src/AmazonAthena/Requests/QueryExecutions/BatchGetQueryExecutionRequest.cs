using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.QueryExecutions;

/// <summary>
/// The inputs of the BatchGetQueryExecution operation.
/// </summary>
public sealed record BatchGetQueryExecutionRequest
{
    public required XAmzTargetAmazonAthenaQueryExecutionsApi XAmzTarget { get; init; }
}
