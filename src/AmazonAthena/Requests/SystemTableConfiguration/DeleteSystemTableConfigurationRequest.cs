using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.SystemTableConfiguration;

/// <summary>
/// The inputs of the DeleteSystemTableConfiguration operation.
/// </summary>
public sealed record DeleteSystemTableConfigurationRequest
{
    public required XAmzTargetDeleteSystemTableConfiguration XAmzTarget { get; init; }
}
