using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record StartSessionRequest
{
    /// <summary>
    /// The session description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The workgroup to which the session belongs.
    /// </summary>
    [JsonPropertyName("WorkGroup")]
    public required string WorkGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("EngineConfiguration")]
    public required EngineConfiguration EngineConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the execution role used to access user resources for Spark sessions and Identity Center enabled workgroups. This property applies only to Spark enabled workgroups and Identity Center enabled workgroups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRole")]
    public string? ExecutionRole { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfiguration")]
    public MonitoringConfiguration? MonitoringConfiguration { get; init; }

    /// <summary>
    /// The notebook version. This value is supplied automatically for notebook sessions in the Athena console and is not required for programmatic session access. The only valid notebook version is Athena notebook version 1. If you specify a value for NotebookVersion, you must also specify a value for NotebookId. See EngineConfiguration$AdditionalConfigs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookVersion")]
    public string? NotebookVersion { get; init; }

    /// <summary>
    /// The idle timeout in minutes for the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionIdleTimeoutInMinutes")]
    public int? SessionIdleTimeoutInMinutes { get; init; }

    /// <summary>
    /// A unique case-sensitive string used to ensure the request to create the session is idempotent (executes only once). If another StartSessionRequest is received, the same response is returned and another session is not created. If a parameter has changed, an error is returned. This token is listed as not required because Amazon Web Services SDKs (for example the Amazon Web Services SDK for Java) auto-generate the token for users. If you are not using the Amazon Web Services SDK or the Amazon Web Services CLI, you must provide this token or the action will fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// A list of comma separated tags to add to the session that is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Copies the tags from the Workgroup to the Session when.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CopyWorkGroupTags")]
    public bool? CopyWorkGroupTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartSessionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && WorkGroup.ValueEquals(other.WorkGroup)
            && EngineConfiguration.ValueEquals(other.EngineConfiguration)
            && ExecutionRole.ValueEquals(other.ExecutionRole)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && NotebookVersion.ValueEquals(other.NotebookVersion)
            && SessionIdleTimeoutInMinutes.ValueEquals(other.SessionIdleTimeoutInMinutes)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && Tags.ValueEquals(other.Tags)
            && CopyWorkGroupTags.ValueEquals(other.CopyWorkGroupTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(WorkGroup);
        hash.AddValue(EngineConfiguration);
        hash.AddValue(ExecutionRole);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(NotebookVersion);
        hash.AddValue(SessionIdleTimeoutInMinutes);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(Tags);
        hash.AddValue(CopyWorkGroupTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
