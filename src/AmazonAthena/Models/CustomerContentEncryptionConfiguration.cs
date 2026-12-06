using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CustomerContentEncryptionConfiguration
{
    /// <summary>
    /// The customer managed KMS key that is used to encrypt the user's data stores in Athena.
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
