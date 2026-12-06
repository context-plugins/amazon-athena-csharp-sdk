using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record QueryStage
{
    /// <summary>
    /// The identifier for a stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StageId")]
    public int? StageId { get; init; }

    /// <summary>
    /// State of the stage after query execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The number of bytes output from the stage after execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputBytes")]
    public int? OutputBytes { get; init; }

    /// <summary>
    /// The number of rows output from the stage after execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputRows")]
    public int? OutputRows { get; init; }

    /// <summary>
    /// The number of bytes input into the stage for execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputBytes")]
    public int? InputBytes { get; init; }

    /// <summary>
    /// The number of rows input into the stage for execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputRows")]
    public int? InputRows { get; init; }

    /// <summary>
    /// Time taken to execute this stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionTime")]
    public int? ExecutionTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStagePlan")]
    public QueryStagePlanNode? QueryStagePlan { get; init; }

    /// <summary>
    /// List of sub query stages that form this stage execution plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubStages")]
    public IReadOnlyList<QueryStage>? SubStages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryStage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StageId.ValueEquals(other.StageId)
            && State.ValueEquals(other.State)
            && OutputBytes.ValueEquals(other.OutputBytes)
            && OutputRows.ValueEquals(other.OutputRows)
            && InputBytes.ValueEquals(other.InputBytes)
            && InputRows.ValueEquals(other.InputRows)
            && ExecutionTime.ValueEquals(other.ExecutionTime)
            && QueryStagePlan.ValueEquals(other.QueryStagePlan)
            && SubStages.ValueEquals(other.SubStages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StageId);
        hash.AddValue(State);
        hash.AddValue(OutputBytes);
        hash.AddValue(OutputRows);
        hash.AddValue(InputBytes);
        hash.AddValue(InputRows);
        hash.AddValue(ExecutionTime);
        hash.AddValue(QueryStagePlan);
        hash.AddValue(SubStages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
