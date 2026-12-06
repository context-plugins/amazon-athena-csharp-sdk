using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CalculationExecution;

/// <summary>
/// The inputs of the ListCalculationExecutions operation.
/// </summary>
public sealed record ListCalculationExecutionsOperationRequest
{
    public required XAmzTargetListCalculationExecutions XAmzTarget { get; init; }
}
