using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NamedQueries;

/// <summary>
/// The inputs of the ListNamedQueries operation.
/// </summary>
public sealed record ListNamedQueriesRequest
{
    public required XAmzTargetListNamedQueries XAmzTarget { get; init; }
}
