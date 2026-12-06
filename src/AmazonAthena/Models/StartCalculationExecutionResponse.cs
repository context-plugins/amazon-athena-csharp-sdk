using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;
using AmazonAthena.Models.Enums;

namespace AmazonAthena.Models;

public record StartCalculationExecutionResponse
{
    /// <summary>
    /// The calculation execution UUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CalculationExecutionId")]
    public string? CalculationExecutionId { get; init; }

    /// <summary>
    /// CREATING - The calculation is in the process of being created. CREATED - The calculation has been created and is ready to run. QUEUED - The calculation has been queued for processing. RUNNING - The calculation is running. CANCELING - A request to cancel the calculation has been received and the system is working to stop it. CANCELED - The calculation is no longer running as the result of a cancel request. COMPLETED - The calculation has completed without error. FAILED - The calculation failed and is no longer running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVariantHvjxbm? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
