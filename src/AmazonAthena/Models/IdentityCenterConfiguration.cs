using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record IdentityCenterConfiguration
{
    /// <summary>
    /// Specifies whether the workgroup is IAM Identity Center supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableIdentityCenter")]
    public bool? EnableIdentityCenter { get; init; }

    /// <summary>
    /// The IAM Identity Center instance ARN that the workgroup associates to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterInstanceArn")]
    public string? IdentityCenterInstanceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
