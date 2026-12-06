using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record ManagedQueryResultsEncryptionConfiguration
{
    /// <summary>
    /// The ARN of an KMS key for encrypting managed query results.
    /// </summary>
    [JsonPropertyName("KmsKey")]
    public required string KmsKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
