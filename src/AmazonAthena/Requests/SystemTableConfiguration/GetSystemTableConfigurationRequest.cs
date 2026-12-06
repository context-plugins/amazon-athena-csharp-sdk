using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.SystemTableConfiguration;

/// <summary>
/// The inputs of the GetSystemTableConfiguration operation.
/// </summary>
public sealed record GetSystemTableConfigurationRequest
{
    public required XAmzTargetGetSystemTableConfiguration XAmzTarget { get; init; }
}
