using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    public required XAmzTargetAmazonAthenaTagsApi XAmzTarget { get; init; }
}
