using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionEndpoint operation.
/// </summary>
public sealed record GetSessionEndpointOperationRequest
{
    public required XAmzTargetGetSessionEndpoint XAmzTarget { get; init; }
}
