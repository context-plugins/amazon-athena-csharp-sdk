using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record ApplicationDpuSizes
{
    /// <summary>
    /// The name of the supported application runtime (for example, Athena notebook version 1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationRuntimeId")]
    public string? ApplicationRuntimeId { get; init; }

    /// <summary>
    /// A list of the supported DPU sizes that the application runtime supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedDPUSizes")]
    public IReadOnlyList<int>? SupportedDpuSizes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationDpuSizes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationRuntimeId.ValueEquals(other.ApplicationRuntimeId)
            && SupportedDpuSizes.ValueEquals(other.SupportedDpuSizes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationRuntimeId);
        hash.AddValue(SupportedDpuSizes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
