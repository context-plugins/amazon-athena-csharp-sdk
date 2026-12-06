using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.NamedQueries;

/// <summary>
/// The inputs of the CreateNamedQuery operation.
/// </summary>
public sealed record CreateNamedQueryRequest
{
    public required XAmzTargetCreateNamedQuery XAmzTarget { get; init; }
}
