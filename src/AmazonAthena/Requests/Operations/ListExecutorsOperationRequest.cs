using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the ListExecutors operation.
/// </summary>
public sealed record ListExecutorsOperationRequest
{
    public required XAmzTargetListExecutors XAmzTarget { get; init; }
}
