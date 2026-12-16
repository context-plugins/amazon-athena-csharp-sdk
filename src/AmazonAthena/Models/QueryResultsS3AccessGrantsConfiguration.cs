using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record QueryResultsS3AccessGrantsConfiguration
{
    /// <summary>
    /// Specifies whether Amazon S3 access grants are enabled for query results.
    /// </summary>
    [JsonPropertyName("EnableS3AccessGrants")]
    public required bool EnableS3AccessGrants { get; init; }

    /// <summary>
    /// When enabled, appends the user ID as an Amazon S3 path prefix to the query result output location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateUserLevelPrefix")]
    public bool? CreateUserLevelPrefix { get; init; }

    /// <summary>
    /// The authentication type used for Amazon S3 access grants. Currently, only DIRECTORY_IDENTITY is supported.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("AuthenticationType")]
    public string AuthenticationType { get; private init; } = "DIRECTORY_IDENTITY";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
