using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Session;

/// <summary>
/// The inputs of the StartSession operation.
/// </summary>
public sealed record StartSessionOperationRequest
{
    public required XAmzTargetStartSession XAmzTarget { get; init; }
}
