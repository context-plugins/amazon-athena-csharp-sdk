using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NamedQueries;

/// <summary>
/// The inputs of the UpdateNamedQuery operation.
/// </summary>
public sealed record UpdateNamedQueryRequest
{
    public required XAmzTargetUpdateNamedQuery XAmzTarget { get; init; }
}
