using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Tags;

/// <summary>
/// The inputs of the TagResource2 operation.
/// </summary>
public sealed record TagResource2Request
{
    public required XAmzTargetTagResource XAmzTarget { get; init; }
}
