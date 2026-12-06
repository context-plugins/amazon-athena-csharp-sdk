using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record BatchGetQueryExecutionOutput
{
    /// <summary>
    /// Information about a query execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryExecutions")]
    public IReadOnlyList<QueryExecution>? QueryExecutions { get; init; }

    /// <summary>
    /// Information about the query executions that failed to run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedQueryExecutionIds")]
    public IReadOnlyList<UnprocessedQueryExecutionId>? UnprocessedQueryExecutionIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetQueryExecutionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryExecutions.ValueEquals(other.QueryExecutions)
            && UnprocessedQueryExecutionIds.ValueEquals(other.UnprocessedQueryExecutionIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryExecutions);
        hash.AddValue(UnprocessedQueryExecutionIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
