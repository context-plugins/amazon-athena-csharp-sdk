using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record EngineConfiguration
{
    /// <summary>
    /// The number of DPUs to use for the coordinator. A coordinator is a special executor that orchestrates processing work and manages other executors in a notebook session. The default is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoordinatorDpuSize")]
    public int? CoordinatorDpuSize { get; init; }

    /// <summary>
    /// The maximum number of DPUs that can run concurrently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxConcurrentDpus")]
    public int? MaxConcurrentDpus { get; init; }

    /// <summary>
    /// The default number of DPUs to use for executors. An executor is the smallest unit of compute that a notebook session can request from Athena. The default is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultExecutorDpuSize")]
    public int? DefaultExecutorDpuSize { get; init; }

    /// <summary>
    /// Contains additional notebook engine MAP parameter mappings in the form of key-value pairs. To specify an Athena notebook that the Jupyter server will download and serve, specify a value for the StartSessionRequest$NotebookVersion field, and then add a key named NotebookId to AdditionalConfigs that has the value of the Athena notebook ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfigs")]
    public IReadOnlyDictionary<string, string>? AdditionalConfigs
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies custom jar files and Spark properties for use cases like cluster encryption, table formats, and general Spark tuning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SparkProperties")]
    public IReadOnlyDictionary<string, string>? SparkProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The configuration classifications that can be specified for the engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Classifications")]
    public IReadOnlyList<Classification>? Classifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EngineConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoordinatorDpuSize.ValueEquals(other.CoordinatorDpuSize)
            && MaxConcurrentDpus.ValueEquals(other.MaxConcurrentDpus)
            && DefaultExecutorDpuSize.ValueEquals(other.DefaultExecutorDpuSize)
            && AdditionalConfigs.ValueEquals(other.AdditionalConfigs)
            && SparkProperties.ValueEquals(other.SparkProperties)
            && Classifications.ValueEquals(other.Classifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoordinatorDpuSize);
        hash.AddValue(MaxConcurrentDpus);
        hash.AddValue(DefaultExecutorDpuSize);
        hash.AddValue(AdditionalConfigs);
        hash.AddValue(SparkProperties);
        hash.AddValue(Classifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
