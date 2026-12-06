using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.PreparedStatements;

/// <summary>
/// The inputs of the BatchGetPreparedStatement operation.
/// </summary>
public sealed record BatchGetPreparedStatementRequest
{
    public required XAmzTargetAmazonAthenaPreparedStatementsApi XAmzTarget { get; init; }
}
