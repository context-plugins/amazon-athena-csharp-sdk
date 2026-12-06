using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record QueryStagePlanNode
{
    /// <summary>
    /// Name of the query stage plan that describes the operation this stage is performing as part of query execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Information about the operation this query stage plan node is performing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Identifier")]
    public string? Identifier { get; init; }

    /// <summary>
    /// Stage plan information such as name, identifier, sub plans, and remote sources of child plan nodes/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Children")]
    public IReadOnlyList<QueryStagePlanNode>? Children { get; init; }

    /// <summary>
    /// Source plan node IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteSources")]
    public IReadOnlyList<string>? RemoteSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryStagePlanNode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Identifier.ValueEquals(other.Identifier)
            && Children.ValueEquals(other.Children)
            && RemoteSources.ValueEquals(other.RemoteSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Identifier);
        hash.AddValue(Children);
        hash.AddValue(RemoteSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
