using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record QueryRuntimeStatisticsTimeline
{
    /// <summary>
    /// The number of milliseconds that the query was in your query queue waiting for resources. Note that if transient errors occur, Athena might automatically add the query back to the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryQueueTimeInMillis")]
    public int? QueryQueueTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that Athena spends on preprocessing before it submits the query to the engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServicePreProcessingTimeInMillis")]
    public int? ServicePreProcessingTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that Athena took to plan the query processing flow. This includes the time spent retrieving table partitions from the data source. Note that because the query engine performs the query planning, query planning time is a subset of engine processing time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryPlanningTimeInMillis")]
    public int? QueryPlanningTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that the query took to execute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineExecutionTimeInMillis")]
    public int? EngineExecutionTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that Athena took to finalize and publish the query results after the query engine finished running the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceProcessingTimeInMillis")]
    public int? ServiceProcessingTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that Athena took to run the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalExecutionTimeInMillis")]
    public int? TotalExecutionTimeInMillis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
