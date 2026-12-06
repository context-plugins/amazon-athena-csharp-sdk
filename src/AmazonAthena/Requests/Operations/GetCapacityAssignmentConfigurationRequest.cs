using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetCapacityAssignmentConfiguration operation.
/// </summary>
public sealed record GetCapacityAssignmentConfigurationRequest
{
    public required XAmzTargetGetCapacityAssignmentConfiguration XAmzTarget { get; init; }
}
