using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CalculationExecution;

/// <summary>
/// The inputs of the GetCalculationExecution operation.
/// </summary>
public sealed record GetCalculationExecutionOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
