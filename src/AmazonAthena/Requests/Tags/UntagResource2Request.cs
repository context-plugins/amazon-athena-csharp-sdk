using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource2 operation.
/// </summary>
public sealed record UntagResource2Request
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
