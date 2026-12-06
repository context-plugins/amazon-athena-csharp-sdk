using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the PutCapacityAssignmentConfiguration operation.
/// </summary>
public sealed record PutCapacityAssignmentConfigurationRequest
{
    public required XAmzTargetPutCapacityAssignmentConfiguration XAmzTarget { get; init; }
}
