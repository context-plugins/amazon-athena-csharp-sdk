using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.SystemTableConfiguration;

/// <summary>
/// The inputs of the CreateSystemTableConfiguration operation.
/// </summary>
public sealed record CreateSystemTableConfigurationRequest
{
    public required XAmzTargetAmazonAthenaSystemTableConfigurationApi XAmzTarget { get; init; }
}
