using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.PreparedStatements;

/// <summary>
/// The inputs of the GetPreparedStatement operation.
/// </summary>
public sealed record GetPreparedStatementRequest
{
    public required XAmzTargetGetPreparedStatement XAmzTarget { get; init; }
}
