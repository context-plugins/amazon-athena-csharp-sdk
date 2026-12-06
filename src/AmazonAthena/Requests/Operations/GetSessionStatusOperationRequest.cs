using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionStatus operation.
/// </summary>
public sealed record GetSessionStatusOperationRequest
{
    public required XAmzTargetGetSessionStatus XAmzTarget { get; init; }
}
