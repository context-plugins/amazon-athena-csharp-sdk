using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.PreparedStatements;

/// <summary>
/// The inputs of the DeletePreparedStatement operation.
/// </summary>
public sealed record DeletePreparedStatementRequest
{
    public required XAmzTargetDeletePreparedStatement XAmzTarget { get; init; }
}
