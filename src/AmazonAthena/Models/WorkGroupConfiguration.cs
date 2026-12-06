using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record WorkGroupConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultConfiguration")]
    public ResultConfiguration? ResultConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedQueryResultsConfiguration")]
    public ManagedQueryResultsConfiguration? ManagedQueryResultsConfiguration { get; init; }

    /// <summary>
    /// If set to "true", the settings for the workgroup override client-side settings. If set to "false", client-side settings are used. This property is not required for Apache Spark enabled workgroups. For more information, see Workgroup Settings Override Client-Side Settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnforceWorkGroupConfiguration")]
    public bool? EnforceWorkGroupConfiguration { get; init; }

    /// <summary>
    /// Indicates that the Amazon CloudWatch metrics are enabled for the workgroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublishCloudWatchMetricsEnabled")]
    public bool? PublishCloudWatchMetricsEnabled { get; init; }

    /// <summary>
    /// The upper data usage limit (cutoff) for the amount of bytes a single query in a workgroup is allowed to scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BytesScannedCutoffPerQuery")]
    public int? BytesScannedCutoffPerQuery { get; init; }

    /// <summary>
    /// If set to true, allows members assigned to a workgroup to reference Amazon S3 Requester Pays buckets in queries. If set to false, workgroup members cannot query data from Requester Pays buckets, and queries that retrieve data from Requester Pays buckets cause an error. The default is false. For more information about Requester Pays buckets, see Requester Pays Buckets in the Amazon Simple Storage Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequesterPaysEnabled")]
    public bool? RequesterPaysEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public EngineVersion? EngineVersion { get; init; }

    /// <summary>
    /// Specifies a user defined JSON string that is passed to the notebook engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfiguration")]
    public string? AdditionalConfiguration { get; init; }

    /// <summary>
    /// The ARN of the execution role used to access user resources for Spark sessions and IAM Identity Center enabled workgroups. This property applies only to Spark enabled workgroups and IAM Identity Center enabled workgroups. The property is required for IAM Identity Center enabled workgroups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRole")]
    public string? ExecutionRole { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfiguration")]
    public MonitoringConfiguration? MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineConfiguration")]
    public EngineConfiguration? EngineConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerContentEncryptionConfiguration")]
    public CustomerContentEncryptionConfiguration? CustomerContentEncryptionConfiguration { get; init; }

    /// <summary>
    /// Enforces a minimal level of encryption for the workgroup for query and calculation results that are written to Amazon S3. When enabled, workgroup users can set encryption only to the minimum level set by the administrator or higher when they submit queries. The EnforceWorkGroupConfiguration setting takes precedence over the EnableMinimumEncryptionConfiguration flag. This means that if EnforceWorkGroupConfiguration is true, the EnableMinimumEncryptionConfiguration flag is ignored, and the workgroup configuration for encryption is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableMinimumEncryptionConfiguration")]
    public bool? EnableMinimumEncryptionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterConfiguration")]
    public IdentityCenterConfiguration? IdentityCenterConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultsS3AccessGrantsConfiguration")]
    public QueryResultsS3AccessGrantsConfiguration? QueryResultsS3AccessGrantsConfiguration { get; init; }

    /// <summary>
    /// The read-only enablement status of each system table for the account. This field is returned by GetWorkGroup and is ignored on write.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemTableStatuses")]
    public IReadOnlyList<SystemTableStatus>? SystemTableStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkGroupConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResultConfiguration.ValueEquals(other.ResultConfiguration)
            && ManagedQueryResultsConfiguration.ValueEquals(other.ManagedQueryResultsConfiguration)
            && EnforceWorkGroupConfiguration.ValueEquals(other.EnforceWorkGroupConfiguration)
            && PublishCloudWatchMetricsEnabled.ValueEquals(other.PublishCloudWatchMetricsEnabled)
            && BytesScannedCutoffPerQuery.ValueEquals(other.BytesScannedCutoffPerQuery)
            && RequesterPaysEnabled.ValueEquals(other.RequesterPaysEnabled)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AdditionalConfiguration.ValueEquals(other.AdditionalConfiguration)
            && ExecutionRole.ValueEquals(other.ExecutionRole)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && EngineConfiguration.ValueEquals(other.EngineConfiguration)
            && CustomerContentEncryptionConfiguration.ValueEquals(other.CustomerContentEncryptionConfiguration)
            && EnableMinimumEncryptionConfiguration.ValueEquals(other.EnableMinimumEncryptionConfiguration)
            && IdentityCenterConfiguration.ValueEquals(other.IdentityCenterConfiguration)
            && QueryResultsS3AccessGrantsConfiguration.ValueEquals(other.QueryResultsS3AccessGrantsConfiguration)
            && SystemTableStatuses.ValueEquals(other.SystemTableStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResultConfiguration);
        hash.AddValue(ManagedQueryResultsConfiguration);
        hash.AddValue(EnforceWorkGroupConfiguration);
        hash.AddValue(PublishCloudWatchMetricsEnabled);
        hash.AddValue(BytesScannedCutoffPerQuery);
        hash.AddValue(RequesterPaysEnabled);
        hash.AddValue(EngineVersion);
        hash.AddValue(AdditionalConfiguration);
        hash.AddValue(ExecutionRole);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(EngineConfiguration);
        hash.AddValue(CustomerContentEncryptionConfiguration);
        hash.AddValue(EnableMinimumEncryptionConfiguration);
        hash.AddValue(IdentityCenterConfiguration);
        hash.AddValue(QueryResultsS3AccessGrantsConfiguration);
        hash.AddValue(SystemTableStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
