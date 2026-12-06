using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.Operations;

/// <summary>
/// The inputs of the GetCalculationExecutionCode operation.
/// </summary>
public sealed record GetCalculationExecutionCodeOperationRequest
{
    public required XAmzTargetGetCalculationExecutionCode XAmzTarget { get; init; }
}
