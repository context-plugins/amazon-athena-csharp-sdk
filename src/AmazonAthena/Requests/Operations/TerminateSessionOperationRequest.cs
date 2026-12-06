using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the TerminateSession operation.
/// </summary>
public sealed record TerminateSessionOperationRequest
{
    public required XAmzTargetAmazonAthenaOperationsApi XAmzTarget { get; init; }
}
