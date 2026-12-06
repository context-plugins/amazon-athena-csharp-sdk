using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record TableMetadata
{
    /// <summary>
    /// The name of the table.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time that the table was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The last time the table was accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAccessTime")]
    public DateTimeOffset? LastAccessTime { get; init; }

    /// <summary>
    /// The type of table. In Athena, only EXTERNAL_TABLE is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableType")]
    public string? TableType { get; init; }

    /// <summary>
    /// A list of the columns in the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Columns")]
    public IReadOnlyList<Column>? Columns { get; init; }

    /// <summary>
    /// A list of the partition keys in the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionKeys")]
    public IReadOnlyList<Column>? PartitionKeys { get; init; }

    /// <summary>
    /// A set of custom key/value pairs for table properties.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TableMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && CreateTime.ValueEquals(other.CreateTime)
            && LastAccessTime.ValueEquals(other.LastAccessTime)
            && TableType.ValueEquals(other.TableType)
            && Columns.ValueEquals(other.Columns)
            && PartitionKeys.ValueEquals(other.PartitionKeys)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(CreateTime);
        hash.AddValue(LastAccessTime);
        hash.AddValue(TableType);
        hash.AddValue(Columns);
        hash.AddValue(PartitionKeys);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
