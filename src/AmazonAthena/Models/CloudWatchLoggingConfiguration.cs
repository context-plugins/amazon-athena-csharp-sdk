using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CloudWatchLoggingConfiguration
{
    /// <summary>
    /// Enables CloudWatch logging.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// The name of the log group in Amazon CloudWatch Logs where you want to publish your logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroup")]
    public string? LogGroup { get; init; }

    /// <summary>
    /// Prefix for the CloudWatch log stream name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogStreamNamePrefix")]
    public string? LogStreamNamePrefix { get; init; }

    /// <summary>
    /// The types of logs that you want to publish to CloudWatch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogTypes")]
    public IReadOnlyDictionary<string, JsonElement>? LogTypes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudWatchLoggingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && LogGroup.ValueEquals(other.LogGroup)
            && LogStreamNamePrefix.ValueEquals(other.LogStreamNamePrefix)
            && LogTypes.ValueEquals(other.LogTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(LogGroup);
        hash.AddValue(LogStreamNamePrefix);
        hash.AddValue(LogTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
