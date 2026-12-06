using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Databases;

/// <summary>
/// The inputs of the ListDatabases operation.
/// </summary>
public sealed record ListDatabasesRequest
{
    public required XAmzTargetListDatabases XAmzTarget { get; init; }
}
