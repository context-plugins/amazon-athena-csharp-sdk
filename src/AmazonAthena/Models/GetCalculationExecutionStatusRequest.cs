using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetCalculationExecutionStatusRequest
{
    /// <summary>
    /// The calculation execution UUID.
    /// </summary>
    [JsonPropertyName("CalculationExecutionId")]
    public required string CalculationExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
