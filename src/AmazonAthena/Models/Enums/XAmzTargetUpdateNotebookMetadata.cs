using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateNotebookMetadata>))]
public sealed class XAmzTargetUpdateNotebookMetadata : OpenStringEnum<XAmzTargetUpdateNotebookMetadata>
{
    private XAmzTargetUpdateNotebookMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateNotebookMetadata AmazonAthenaUpdateNotebookMetadata = new(
        "AmazonAthena.UpdateNotebookMetadata");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateNotebookMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateNotebookMetadata => onAmazonAthenaUpdateNotebookMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateNotebookMetadata, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateNotebookMetadata) onAmazonAthenaUpdateNotebookMetadata();
        else otherwise(Value);
    }
}
