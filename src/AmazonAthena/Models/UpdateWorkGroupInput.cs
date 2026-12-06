using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;
using AmazonAthena.Models.Enums;

namespace AmazonAthena.Models;

public record UpdateWorkGroupInput
{
    /// <summary>
    /// The specified workgroup that will be updated.
    /// </summary>
    [JsonPropertyName("WorkGroup")]
    public required string WorkGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The workgroup description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationUpdates")]
    public WorkGroupConfigurationUpdates? ConfigurationUpdates { get; init; }

    /// <summary>
    /// The workgroup state that will be updated for the given workgroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateUpdateWorkGroupInput? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
