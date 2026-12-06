using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CalculationExecution;

/// <summary>
/// The inputs of the StopCalculationExecution operation.
/// </summary>
public sealed record StopCalculationExecutionOperationRequest
{
    public required XAmzTargetStopCalculationExecution XAmzTarget { get; init; }
}
