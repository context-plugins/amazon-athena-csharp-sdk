using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetDataCatalogOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataCatalog")]
    public DataCatalog? DataCatalog { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
