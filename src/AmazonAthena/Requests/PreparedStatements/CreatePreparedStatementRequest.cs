using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.PreparedStatements;

/// <summary>
/// The inputs of the CreatePreparedStatement operation.
/// </summary>
public sealed record CreatePreparedStatementRequest
{
    public required XAmzTargetCreatePreparedStatement XAmzTarget { get; init; }
}
