using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.PreparedStatements;

/// <summary>
/// The inputs of the UpdatePreparedStatement operation.
/// </summary>
public sealed record UpdatePreparedStatementRequest
{
    public required XAmzTargetUpdatePreparedStatement XAmzTarget { get; init; }
}
