using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record QueryExecutionStatistics
{
    /// <summary>
    /// The number of milliseconds that the query took to execute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineExecutionTimeInMillis")]
    public int? EngineExecutionTimeInMillis { get; init; }

    /// <summary>
    /// The number of bytes in the data that was queried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataScannedInBytes")]
    public int? DataScannedInBytes { get; init; }

    /// <summary>
    /// The location and file name of a data manifest file. The manifest file is saved to the Athena query results location in Amazon S3. The manifest file tracks files that the query wrote to Amazon S3. If the query fails, the manifest file also tracks files that the query intended to write. The manifest is useful for identifying orphaned files resulting from a failed query. For more information, see Working with Query Results, Output Files, and Query History in the Amazon Athena User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataManifestLocation")]
    public string? DataManifestLocation { get; init; }

    /// <summary>
    /// The number of milliseconds that Athena took to run the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalExecutionTimeInMillis")]
    public int? TotalExecutionTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that the query was in your query queue waiting for resources. Note that if transient errors occur, Athena might automatically add the query back to the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryQueueTimeInMillis")]
    public int? QueryQueueTimeInMillis { get; init; }

    /// <summary>
    /// The number of milliseconds that Athena took to preprocess the query before submitting the query to the query engine.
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
    /// The number of milliseconds that Athena took to finalize and publish the query results after the query engine finished running the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceProcessingTimeInMillis")]
    public int? ServiceProcessingTimeInMillis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultReuseInformation")]
    public ResultReuseInformation? ResultReuseInformation { get; init; }

    /// <summary>
    /// The number of Data Processing Units (DPUs) that Athena used to run the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DpuCount")]
    public double? DpuCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
