using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record UpdateSystemTableConfigurationInput
{
    /// <summary>
    /// The system table configuration to update. The only accepted value is ALL.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("TableName")]
    public string TableName { get; private init; } = "ALL";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the AWS Key Management Service (AWS KMS) key to use for encrypting the system table data. The encryption key is immutable while the system table exists, so a change takes effect only after the table has been deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
