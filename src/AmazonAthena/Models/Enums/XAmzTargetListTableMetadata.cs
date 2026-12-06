using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTableMetadata>))]
public sealed class XAmzTargetListTableMetadata : OpenStringEnum<XAmzTargetListTableMetadata>
{
    private XAmzTargetListTableMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTableMetadata AmazonAthenaListTableMetadata = new(
        "AmazonAthena.ListTableMetadata");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListTableMetadata, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListTableMetadata => onAmazonAthenaListTableMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListTableMetadata, Action<string> otherwise)
    {
        if (this == AmazonAthenaListTableMetadata) onAmazonAthenaListTableMetadata();
        else otherwise(Value);
    }
}
