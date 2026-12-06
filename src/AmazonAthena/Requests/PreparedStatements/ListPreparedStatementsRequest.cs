using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.PreparedStatements;

/// <summary>
/// The inputs of the ListPreparedStatements operation.
/// </summary>
public sealed record ListPreparedStatementsRequest
{
    public required XAmzTargetListPreparedStatements XAmzTarget { get; init; }
}
