using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record WorkGroupConfigurationUpdates
{
    /// <summary>
    /// If set to "true", the settings for the workgroup override client-side settings. If set to "false" client-side settings are used. For more information, see Workgroup Settings Override Client-Side Settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnforceWorkGroupConfiguration")]
    public bool? EnforceWorkGroupConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultConfigurationUpdates")]
    public ResultConfigurationUpdates? ResultConfigurationUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedQueryResultsConfigurationUpdates")]
    public ManagedQueryResultsConfigurationUpdates? ManagedQueryResultsConfigurationUpdates { get; init; }

    /// <summary>
    /// Indicates whether this workgroup enables publishing metrics to Amazon CloudWatch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublishCloudWatchMetricsEnabled")]
    public bool? PublishCloudWatchMetricsEnabled { get; init; }

    /// <summary>
    /// The upper limit (cutoff) for the amount of bytes a single query in a workgroup is allowed to scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BytesScannedCutoffPerQuery")]
    public int? BytesScannedCutoffPerQuery { get; init; }

    /// <summary>
    /// Indicates that the data usage control limit per query is removed. WorkGroupConfiguration$BytesScannedCutoffPerQuery
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveBytesScannedCutoffPerQuery")]
    public bool? RemoveBytesScannedCutoffPerQuery { get; init; }

    /// <summary>
    /// If set to true, allows members assigned to a workgroup to specify Amazon S3 Requester Pays buckets in queries. If set to false, workgroup members cannot query data from Requester Pays buckets, and queries that retrieve data from Requester Pays buckets cause an error. The default is false. For more information about Requester Pays buckets, see Requester Pays Buckets in the Amazon Simple Storage Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterPaysEnabled")]
    public bool? RequesterPaysEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public EngineVersion? EngineVersion { get; init; }

    /// <summary>
    /// Removes content encryption configuration from an Apache Spark-enabled Athena workgroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveCustomerContentEncryptionConfiguration")]
    public bool? RemoveCustomerContentEncryptionConfiguration { get; init; }

    /// <summary>
    /// Contains a user defined string in JSON format for a Spark-enabled workgroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfiguration")]
    public string? AdditionalConfiguration { get; init; }

    /// <summary>
    /// The ARN of the execution role used to access user resources for Spark sessions and Identity Center enabled workgroups. This property applies only to Spark enabled workgroups and Identity Center enabled workgroups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRole")]
    public string? ExecutionRole { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerContentEncryptionConfiguration")]
    public CustomerContentEncryptionConfiguration? CustomerContentEncryptionConfiguration { get; init; }

    /// <summary>
    /// Enforces a minimal level of encryption for the workgroup for query and calculation results that are written to Amazon S3. When enabled, workgroup users can set encryption only to the minimum level set by the administrator or higher when they submit queries. This setting does not apply to Spark-enabled workgroups. The EnforceWorkGroupConfiguration setting takes precedence over the EnableMinimumEncryptionConfiguration flag. This means that if EnforceWorkGroupConfiguration is true, the EnableMinimumEncryptionConfiguration flag is ignored, and the workgroup configuration for encryption is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableMinimumEncryptionConfiguration")]
    public bool? EnableMinimumEncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultsS3AccessGrantsConfiguration")]
    public QueryResultsS3AccessGrantsConfiguration? QueryResultsS3AccessGrantsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfiguration")]
    public MonitoringConfiguration? MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineConfiguration")]
    public EngineConfiguration? EngineConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
