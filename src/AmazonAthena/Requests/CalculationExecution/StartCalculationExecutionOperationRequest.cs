using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CalculationExecution;

/// <summary>
/// The inputs of the StartCalculationExecution operation.
/// </summary>
public sealed record StartCalculationExecutionOperationRequest
{
    public required XAmzTargetStartCalculationExecution XAmzTarget { get; init; }
}
