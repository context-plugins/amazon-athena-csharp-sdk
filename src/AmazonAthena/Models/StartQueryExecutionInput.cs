using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record StartQueryExecutionInput
{
    /// <summary>
    /// The SQL query statements to be executed.
    /// </summary>
    [JsonPropertyName("QueryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique case-sensitive string used to ensure the request to create the query is idempotent (executes only once). If another StartQueryExecution request is received, the same response is returned and another query is not created. An error is returned if a parameter, such as QueryString, has changed. A call to StartQueryExecution that uses a previous client request token returns the same QueryExecutionId even if the requester doesn't have permission on the tables specified in QueryString. This token is listed as not required because Amazon Web Services SDKs (for example the Amazon Web Services
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryExecutionContext")]
    public QueryExecutionContext? QueryExecutionContext { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultConfiguration")]
    public ResultConfiguration? ResultConfiguration { get; init; }

    /// <summary>
    /// The name of the workgroup in which the query is being started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkGroup")]
    public string? WorkGroup { get; init; }

    /// <summary>
    /// A list of values for the parameters in a query. The values are applied sequentially to the parameters in the query in the order in which the parameters occur.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionParameters")]
    public IReadOnlyList<string>? ExecutionParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultReuseConfiguration")]
    public ResultReuseConfiguration? ResultReuseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineConfiguration")]
    public EngineConfiguration? EngineConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartQueryExecutionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryString.ValueEquals(other.QueryString)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && QueryExecutionContext.ValueEquals(other.QueryExecutionContext)
            && ResultConfiguration.ValueEquals(other.ResultConfiguration)
            && WorkGroup.ValueEquals(other.WorkGroup)
            && ExecutionParameters.ValueEquals(other.ExecutionParameters)
            && ResultReuseConfiguration.ValueEquals(other.ResultReuseConfiguration)
            && EngineConfiguration.ValueEquals(other.EngineConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryString);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(QueryExecutionContext);
        hash.AddValue(ResultConfiguration);
        hash.AddValue(WorkGroup);
        hash.AddValue(ExecutionParameters);
        hash.AddValue(ResultReuseConfiguration);
        hash.AddValue(EngineConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
