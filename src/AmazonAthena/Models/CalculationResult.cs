using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CalculationResult
{
    /// <summary>
    /// The Amazon S3 location of the stdout file for the calculation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StdOutS3Uri")]
    public string? StdOutS3Uri { get; init; }

    /// <summary>
    /// The Amazon S3 location of the stderr error messages file for the calculation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StdErrorS3Uri")]
    public string? StdErrorS3Uri { get; init; }

    /// <summary>
    /// The Amazon S3 location of the folder for the calculation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultS3Uri")]
    public string? ResultS3Uri { get; init; }

    /// <summary>
    /// The data format of the calculation result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultType")]
    public string? ResultType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
