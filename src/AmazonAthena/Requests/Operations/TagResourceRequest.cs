using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
