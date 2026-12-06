using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NamedQueries;

/// <summary>
/// The inputs of the GetNamedQuery operation.
/// </summary>
public sealed record GetNamedQueryRequest
{
    public required XAmzTargetGetNamedQuery XAmzTarget { get; init; }
}
