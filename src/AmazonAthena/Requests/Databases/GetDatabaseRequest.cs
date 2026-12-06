using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Databases;

/// <summary>
/// The inputs of the GetDatabase operation.
/// </summary>
public sealed record GetDatabaseRequest
{
    public required XAmzTargetAmazonAthenaDatabasesApi XAmzTarget { get; init; }
}
