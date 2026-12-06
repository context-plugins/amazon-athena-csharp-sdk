using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;
using AmazonAthena.Models.Enums;

namespace AmazonAthena.Models;

public record NotebookMetadata
{
    /// <summary>
    /// The notebook ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookId")]
    public string? NotebookId { get; init; }

    /// <summary>
    /// The name of the notebook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The name of the Spark enabled workgroup to which the notebook belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkGroup")]
    public string? WorkGroup { get; init; }

    /// <summary>
    /// The time when the notebook was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The type of notebook. Currently, the only valid type is IPYNB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonAthenaNotebookApi? Type { get; init; }

    /// <summary>
    /// The time when the notebook was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
