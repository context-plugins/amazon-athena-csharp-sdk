using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.SystemTableConfiguration;

/// <summary>
/// The inputs of the UpdateSystemTableConfiguration operation.
/// </summary>
public sealed record UpdateSystemTableConfigurationRequest
{
    public required XAmzTargetUpdateSystemTableConfiguration XAmzTarget { get; init; }
}
