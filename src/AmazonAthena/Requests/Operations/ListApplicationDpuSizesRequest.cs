using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the ListApplicationDpuSizes operation.
/// </summary>
public sealed record ListApplicationDpuSizesRequest
{
    public required XAmzTargetListApplicationDpuSizes XAmzTarget { get; init; }
}
