using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaNotebookMetadataApi>))]
public sealed class XAmzTargetAmazonAthenaNotebookMetadataApi : OpenStringEnum<XAmzTargetAmazonAthenaNotebookMetadataApi>
{
    private XAmzTargetAmazonAthenaNotebookMetadataApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaNotebookMetadataApi AmazonAthenaGetNotebookMetadata = new(
        "AmazonAthena.GetNotebookMetadata");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetNotebookMetadata, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetNotebookMetadata => onAmazonAthenaGetNotebookMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetNotebookMetadata, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetNotebookMetadata) onAmazonAthenaGetNotebookMetadata();
        else otherwise(Value);
    }
}
