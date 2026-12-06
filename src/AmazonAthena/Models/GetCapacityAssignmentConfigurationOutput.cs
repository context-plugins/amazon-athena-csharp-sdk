using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetCapacityAssignmentConfigurationOutput
{
    [JsonPropertyName("CapacityAssignmentConfiguration")]
    public required CapacityAssignmentConfiguration CapacityAssignmentConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
