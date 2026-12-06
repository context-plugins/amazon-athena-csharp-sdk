using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListNotebookMetadata>))]
public sealed class XAmzTargetListNotebookMetadata : OpenStringEnum<XAmzTargetListNotebookMetadata>
{
    private XAmzTargetListNotebookMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListNotebookMetadata AmazonAthenaListNotebookMetadata = new(
        "AmazonAthena.ListNotebookMetadata");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListNotebookMetadata, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListNotebookMetadata => onAmazonAthenaListNotebookMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListNotebookMetadata, Action<string> otherwise)
    {
        if (this == AmazonAthenaListNotebookMetadata) onAmazonAthenaListNotebookMetadata();
        else otherwise(Value);
    }
}
