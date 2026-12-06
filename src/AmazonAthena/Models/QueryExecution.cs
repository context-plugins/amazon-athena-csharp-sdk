using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;
using AmazonAthena.Models.Enums;

namespace AmazonAthena.Models;

public record QueryExecution
{
    /// <summary>
    /// The unique identifier for each query execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryExecutionId")]
    public string? QueryExecutionId { get; init; }

    /// <summary>
    /// The SQL query statements which the query execution ran.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Query")]
    public string? Query { get; init; }

    /// <summary>
    /// The type of query statement that was run. DDL indicates DDL query statements. DML indicates DML (Data Manipulation Language) query statements, such as CREATE TABLE AS SELECT. UTILITY indicates query statements other than DDL and DML, such as SHOW CREATE TABLE, EXPLAIN, DESCRIBE, or SHOW TABLES.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatementType")]
    public StatementType? StatementType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedQueryResultsConfiguration")]
    public ManagedQueryResultsConfiguration? ManagedQueryResultsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultConfiguration")]
    public ResultConfiguration? ResultConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultReuseConfiguration")]
    public ResultReuseConfiguration? ResultReuseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryExecutionContext")]
    public QueryExecutionContext? QueryExecutionContext { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public QueryExecutionStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statistics")]
    public QueryExecutionStatistics? Statistics { get; init; }

    /// <summary>
    /// The name of the workgroup in which the query ran.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkGroup")]
    public string? WorkGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public EngineVersion? EngineVersion { get; init; }

    /// <summary>
    /// A list of values for the parameters in a query. The values are applied sequentially to the parameters in the query in the order in which the parameters occur. The list of parameters is not returned in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionParameters")]
    public IReadOnlyList<string>? ExecutionParameters { get; init; }

    /// <summary>
    /// The kind of query statement that was run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubstatementType")]
    public string? SubstatementType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultsS3AccessGrantsConfiguration")]
    public QueryResultsS3AccessGrantsConfiguration? QueryResultsS3AccessGrantsConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryExecution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryExecutionId.ValueEquals(other.QueryExecutionId)
            && Query.ValueEquals(other.Query)
            && StatementType.ValueEquals(other.StatementType)
            && ManagedQueryResultsConfiguration.ValueEquals(other.ManagedQueryResultsConfiguration)
            && ResultConfiguration.ValueEquals(other.ResultConfiguration)
            && ResultReuseConfiguration.ValueEquals(other.ResultReuseConfiguration)
            && QueryExecutionContext.ValueEquals(other.QueryExecutionContext)
            && Status.ValueEquals(other.Status)
            && Statistics.ValueEquals(other.Statistics)
            && WorkGroup.ValueEquals(other.WorkGroup)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && ExecutionParameters.ValueEquals(other.ExecutionParameters)
            && SubstatementType.ValueEquals(other.SubstatementType)
            && QueryResultsS3AccessGrantsConfiguration.ValueEquals(other.QueryResultsS3AccessGrantsConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryExecutionId);
        hash.AddValue(Query);
        hash.AddValue(StatementType);
        hash.AddValue(ManagedQueryResultsConfiguration);
        hash.AddValue(ResultConfiguration);
        hash.AddValue(ResultReuseConfiguration);
        hash.AddValue(QueryExecutionContext);
        hash.AddValue(Status);
        hash.AddValue(Statistics);
        hash.AddValue(WorkGroup);
        hash.AddValue(EngineVersion);
        hash.AddValue(ExecutionParameters);
        hash.AddValue(SubstatementType);
        hash.AddValue(QueryResultsS3AccessGrantsConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
