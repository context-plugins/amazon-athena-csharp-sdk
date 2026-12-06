using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Session;

/// <summary>
/// The inputs of the GetSession operation.
/// </summary>
public sealed record GetSessionOperationRequest
{
    public required XAmzTargetAmazonAthenaSessionApi XAmzTarget { get; init; }
}
