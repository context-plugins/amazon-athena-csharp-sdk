using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NamedQueries;

/// <summary>
/// The inputs of the DeleteNamedQuery operation.
/// </summary>
public sealed record DeleteNamedQueryRequest
{
    public required XAmzTargetDeleteNamedQuery XAmzTarget { get; init; }
}
