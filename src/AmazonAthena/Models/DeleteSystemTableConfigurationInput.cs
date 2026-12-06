using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record DeleteSystemTableConfigurationInput
{
    /// <summary>
    /// The system table configuration to delete. The only accepted value is ALL.
    /// </summary>
    [JsonPropertyName("TableName")]
    public string TableName { get; } = "ALL";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
