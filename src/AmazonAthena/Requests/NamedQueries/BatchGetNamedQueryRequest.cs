using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NamedQueries;

/// <summary>
/// The inputs of the BatchGetNamedQuery operation.
/// </summary>
public sealed record BatchGetNamedQueryRequest
{
    public required XAmzTargetAmazonAthenaNamedQueriesApi XAmzTarget { get; init; }
}
