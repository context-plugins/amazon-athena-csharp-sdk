using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetCalculationExecutionStatus operation.
/// </summary>
public sealed record GetCalculationExecutionStatusOperationRequest
{
    public required XAmzTargetGetCalculationExecutionStatus XAmzTarget { get; init; }
}
